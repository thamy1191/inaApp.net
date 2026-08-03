using AutoMapper;
using inaApp.Common.Enums;
using inaApp.Common.Exception;
using inaApp.Common.Interface;
using inaApp.Common.Response;
using inaApp.Data;
using inaApp.DTOs.Facturas;
using inaApp.Entities;
using inaApp.Repository;
using Microsoft.EntityFrameworkCore;

namespace inaApp.Services
{
    public class FacturaService : IFacturaService
    {
        private readonly IFacturaRepository _facturaRepo;
        private readonly IGenericRepository<Producto> _productoRepo;
        private readonly IGenericRepository<Cliente> _clienteRepo;
        private readonly ApplicationDbContext _context;
        private readonly IMapper _mapper;

        public FacturaService(
            IFacturaRepository facturaRepo,
            IGenericRepository<Producto> productoRepo,
            IGenericRepository<Cliente> clienteRepo,
            ApplicationDbContext context,
            IMapper mapper)
        {
            _facturaRepo = facturaRepo;
            _productoRepo = productoRepo;
            _clienteRepo = clienteRepo;
            _context = context;
            _mapper = mapper;
        }

        public async Task<Response<List<FacturaListDTO>>> ObtenerTodosAsync()
        {
            var lista = await _facturaRepo.ObtenerTodosAsync();

            if (!lista.Any())
                throw new NotFoundException("No se encontraron facturas.");

            return new Response<List<FacturaListDTO>>
            {
                Data = _mapper.Map<List<FacturaListDTO>>(lista),
                Message = "Facturas obtenidas exitosamente.",
                Success = true
            };
        }

        public async Task<Response<FacturaResponseDTO>> ObtenerPorIdAsync(int id)
        {
            var factura = await _facturaRepo.ObtenerPorIdAsync(id);

            if (factura is null)
                throw new NotFoundException($"La factura con id {id} no existe.");

            return new Response<FacturaResponseDTO>
            {
                Data = _mapper.Map<FacturaResponseDTO>(factura),
                Message = "Factura obtenida exitosamente.",
                Success = true
            };
        }

        public async Task<Response<FacturaResponseDTO>> CrearAsync(FacturaCreateDTO dto)
        {
            if (dto.Detalles is null || !dto.Detalles.Any())
                throw new ArgumentException("Debe agregar al menos un producto a la factura.");

            var idsDuplicados = dto.Detalles.GroupBy(d => d.ProductoId).Where(g => g.Count() > 1);
            if (idsDuplicados.Any())
                throw new DuplicateNameException("No se puede agregar el mismo producto más de una vez en la factura.");

            var cliente = await _clienteRepo.ObtenerPorIdAsync(dto.ClienteId);
            if (cliente is null)
                throw new NotFoundException($"El cliente con id {dto.ClienteId} no existe o está inactivo.");

            if (dto.Descuento < 0)
                throw new ArgumentException("El descuento no puede ser negativo.");

            var detallesFactura = new List<FacturaDetalle>();
            decimal subtotalFactura = 0;
            decimal impuestoTotal = 0;
            decimal descuentoTotalLineas = 0;

            foreach (var linea in dto.Detalles)
            {
                if (linea.Cantidad <= 0)
                    throw new ArgumentException($"La cantidad para el producto {linea.ProductoId} debe ser mayor a 0.");

                var producto = await _productoRepo.ObtenerPorIdAsync(linea.ProductoId);
                if (producto is null)
                    throw new NotFoundException($"El producto con id {linea.ProductoId} no existe o está inactivo.");

                if (producto.Precio <= 0)
                    throw new InvalidPriceException($"El producto '{producto.Nombre}' tiene un precio inválido.");

                if (linea.Cantidad > producto.Stock)
                    throw new InvalidStockException($"Stock insuficiente para '{producto.Nombre}'. Disponible: {producto.Stock}.");

                if (linea.PorcentajeDescuento < 0)
                    throw new ArgumentException($"El descuento para '{producto.Nombre}' no puede ser negativo.");

                if (linea.PorcentajeDescuento > producto.DescuentoMaximo)
                    throw new ArgumentException(
                        $"El descuento aplicado a '{producto.Nombre}' ({linea.PorcentajeDescuento}%) supera el máximo permitido ({producto.DescuentoMaximo}%).");

                var subtotalLinea = linea.Cantidad * producto.Precio;
                var descuentoLinea = subtotalLinea * (linea.PorcentajeDescuento / 100);
                var baseConDescuento = subtotalLinea - descuentoLinea;
                var impuestoLinea = baseConDescuento * (producto.PorcentajeImpuesto / 100);
                var totalLinea = baseConDescuento + impuestoLinea;

                subtotalFactura += subtotalLinea;
                impuestoTotal += impuestoLinea;
                descuentoTotalLineas += descuentoLinea;

                detallesFactura.Add(new FacturaDetalle
                {
                    ProductoId = producto.Id,
                    Cantidad = linea.Cantidad,
                    PrecioUnitario = producto.Precio,
                    Subtotal = subtotalLinea,
                    PorcentajeDescuento = linea.PorcentajeDescuento,
                    DescuentoAplicado = descuentoLinea,
                    PorcentajeImpuesto = producto.PorcentajeImpuesto,
                    Impuesto = impuestoLinea,
                    TotalLinea = totalLinea
                });
            }

            // Regla nueva: el descuento adicional no puede superar el subtotal + impuesto
            // (lo que se debería pagar antes de aplicar este descuento general)
            var totalPrevioDescuentoAdicional = subtotalFactura + impuestoTotal;
            if (dto.Descuento > totalPrevioDescuentoAdicional)
                throw new ArgumentException(
                    $"El descuento adicional (₡{dto.Descuento}) no puede superar el total de la factura antes de descuento (₡{totalPrevioDescuentoAdicional}).");

            var descuentoTotal = descuentoTotalLineas + dto.Descuento;
            var total = totalPrevioDescuentoAdicional - dto.Descuento;

            if (total <= 0)
                throw new ArgumentException("El total de la factura debe ser mayor a 0.");

            var numeroFactura = $"FAC-{DateTime.Now:yyyyMMddHHmmss}";
            if (await _facturaRepo.ExisteNumeroFacturaAsync(numeroFactura))
                throw new DuplicateNameException("Ya existe una factura con ese número. Intente nuevamente.");

            var factura = new Factura
            {
                NumeroFactura = numeroFactura,
                Fecha = DateTime.Now,
                ClienteId = dto.ClienteId,
                Subtotal = subtotalFactura,
                Impuesto = impuestoTotal,
                Descuento = descuentoTotal,
                Total = total,
                Estado = true,
                FechaCreacion = DateTime.Now,
                TipoDocumento = Enumeradores.TipoDocumento.FacturaElectronica,
                Detalles = detallesFactura
            };

            using var transaccion = await _context.Database.BeginTransactionAsync();
            try
            {
                await _facturaRepo.CrearAsync(factura);

                foreach (var linea in dto.Detalles)
                {
                    var producto = await _context.Producto.SingleAsync(p => p.Id == linea.ProductoId);
                    producto.Stock -= linea.Cantidad;
                    _context.Producto.Update(producto);
                }
                await _context.SaveChangesAsync();

                await transaccion.CommitAsync();
            }
            catch (Exception)
            {
                await transaccion.RollbackAsync();
                throw;
            }

            var facturaCreada = await _facturaRepo.ObtenerPorIdAsync(factura.Id);

            return new Response<FacturaResponseDTO>
            {
                Data = _mapper.Map<FacturaResponseDTO>(facturaCreada),
                Message = "Factura creada exitosamente.",
                Success = true
            };
        }

        public async Task<Response<bool>> AnularAsync(int id)
        {
            var factura = await _facturaRepo.ObtenerPorIdAsync(id);
            if (factura is null)
                throw new NotFoundException($"La factura con id {id} no existe.");

            if (factura.TipoDocumento == Enumeradores.TipoDocumento.FacturaElectronica)
                throw new ArgumentException(
                    "No se puede anular directamente una Factura Electrónica emitida. Genere una Nota de Crédito para corregirla.");

            var anulada = await _facturaRepo.EliminarAsync(id);

            return new Response<bool>
            {
                Data = anulada,
                Message = "Documento anulado exitosamente.",
                Success = anulada
            };
        }

        public async Task<Response<FacturaResponseDTO>> GenerarNotaCreditoAsync(NotaCreditoCreateDTO dto)
        {
            if (dto.Detalles is null || !dto.Detalles.Any())
                throw new ArgumentException("Debe seleccionar al menos un producto para la Nota de Crédito.");

            if (string.IsNullOrWhiteSpace(dto.Motivo))
                throw new ArgumentException("Debe indicar el motivo de la Nota de Crédito.");

            var facturaOrigen = await _facturaRepo.ObtenerPorIdAsync(dto.FacturaOrigenId);
            if (facturaOrigen is null)
                throw new NotFoundException($"La factura de origen con id {dto.FacturaOrigenId} no existe.");

            if (facturaOrigen.TipoDocumento != Enumeradores.TipoDocumento.FacturaElectronica)
                throw new ArgumentException("Solo se pueden generar Notas de Crédito a partir de una Factura Electrónica.");

            var notasPrevias = await _context.Factura
                .AsNoTracking()
                .Include(f => f.Detalles)
                .Where(f => f.FacturaOrigenId == dto.FacturaOrigenId
                         && f.TipoDocumento == Enumeradores.TipoDocumento.NotaCreditoElectronica
                         && f.Estado == true)
                .ToListAsync();

            var detallesNota = new List<FacturaDetalle>();
            decimal subtotalNota = 0;
            decimal impuestoNota = 0;
            decimal descuentoNota = 0;

            foreach (var linea in dto.Detalles)
            {
                if (linea.Cantidad <= 0)
                    throw new ArgumentException($"La cantidad a acreditar para el producto {linea.ProductoId} debe ser mayor a 0.");

                var lineaOriginal = facturaOrigen.Detalles.FirstOrDefault(d => d.ProductoId == linea.ProductoId);
                if (lineaOriginal is null)
                    throw new NotFoundException($"El producto con id {linea.ProductoId} no forma parte de la factura original.");

                var yaAcreditado = notasPrevias
                    .SelectMany(n => n.Detalles)
                    .Where(d => d.ProductoId == linea.ProductoId)
                    .Sum(d => d.Cantidad);

                var disponibleParaAcreditar = lineaOriginal.Cantidad - yaAcreditado;

                if (linea.Cantidad > disponibleParaAcreditar)
                    throw new ArgumentException(
                        $"No puede acreditar más de {disponibleParaAcreditar} unidad(es) de '{lineaOriginal.Producto.Nombre}' (ya se acreditaron {yaAcreditado} de {lineaOriginal.Cantidad}).");

                var proporcion = (decimal)linea.Cantidad / lineaOriginal.Cantidad;
                var subtotalLinea = lineaOriginal.Subtotal * proporcion;
                var descuentoLinea = lineaOriginal.DescuentoAplicado * proporcion;
                var impuestoLinea = lineaOriginal.Impuesto * proporcion;
                var totalLinea = lineaOriginal.TotalLinea * proporcion;

                subtotalNota += subtotalLinea;
                impuestoNota += impuestoLinea;
                descuentoNota += descuentoLinea;

                detallesNota.Add(new FacturaDetalle
                {
                    ProductoId = linea.ProductoId,
                    Cantidad = linea.Cantidad,
                    PrecioUnitario = lineaOriginal.PrecioUnitario,
                    Subtotal = subtotalLinea,
                    PorcentajeDescuento = lineaOriginal.PorcentajeDescuento,
                    DescuentoAplicado = descuentoLinea,
                    PorcentajeImpuesto = lineaOriginal.PorcentajeImpuesto,
                    Impuesto = impuestoLinea,
                    TotalLinea = totalLinea
                });
            }

            var totalNota = subtotalNota + impuestoNota - descuentoNota;

            var numeroNota = $"NC-{DateTime.Now:yyyyMMddHHmmss}";

            var notaCredito = new Factura
            {
                NumeroFactura = numeroNota,
                Fecha = DateTime.Now,
                ClienteId = facturaOrigen.ClienteId,
                Subtotal = subtotalNota,
                Impuesto = impuestoNota,
                Descuento = descuentoNota,
                Total = totalNota,
                Estado = true,
                FechaCreacion = DateTime.Now,
                TipoDocumento = Enumeradores.TipoDocumento.NotaCreditoElectronica,
                FacturaOrigenId = facturaOrigen.Id,
                TipoDocumentoOrigen = facturaOrigen.TipoDocumento,
                MotivoNotaCredito = dto.Motivo,
                Detalles = detallesNota
            };

            using var transaccion = await _context.Database.BeginTransactionAsync();
            try
            {
                _context.Factura.Add(notaCredito);
                await _context.SaveChangesAsync();

                foreach (var linea in dto.Detalles)
                {
                    var producto = await _context.Producto.SingleAsync(p => p.Id == linea.ProductoId);
                    producto.Stock += linea.Cantidad;
                    _context.Producto.Update(producto);
                }
                await _context.SaveChangesAsync();

                await transaccion.CommitAsync();
            }
            catch (Exception)
            {
                await transaccion.RollbackAsync();
                throw;
            }

            var notaCreada = await _facturaRepo.ObtenerPorIdAsync(notaCredito.Id);

            return new Response<FacturaResponseDTO>
            {
                Data = _mapper.Map<FacturaResponseDTO>(notaCreada),
                Message = "Nota de Crédito generada exitosamente.",
                Success = true
            };
        }
    }
}