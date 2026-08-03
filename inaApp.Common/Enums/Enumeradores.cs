using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace inaApp.Common.Enums

{
    public static class Enumeradores
    {
        public enum TipoIdentificacion
        {

            CedulaFisica = 1,
            CedulaJuridica = 2,
            DIMEX = 3,
            NITE = 4,
            pasaporte = 5,
        }
        public enum TipoVenta
        {
            contado=1,
            creadito=2,
         }

        public enum TipoPago
        {
            Efectivo=1,
            TarjetaCredito=2,
            TarjetaDebito=3,
            TrasferenciaBancaria=4,
            Cheque=5,
            Sinpe=6,

        }

        public enum TipoImpuesto
        {
            Exento,
            IVA1,   
            IVA2,   
            IVA4,   
            IVA13   
        }

        public enum TipoDocumento
        {
            FacturaElectronica,
            NotaCreditoElectronica
        }

    }
}
