using inaApp.DTOs.Facturas;
using inaApp.Common.Response;
namespace inaApp.Services
{
    public interface IFacturaService
    {
        Task<Response<List<FacturaListDTO>>> ObtenerTodosAsync();
        Task<Response<FacturaResponseDTO>> ObtenerPorIdAsync(int id);
        Task<Response<FacturaResponseDTO>> CrearAsync(FacturaCreateDTO dto);
        Task<Response<bool>> AnularAsync(int id);
        Task<Response<FacturaResponseDTO>> GenerarNotaCreditoAsync(NotaCreditoCreateDTO dto);
    }
}