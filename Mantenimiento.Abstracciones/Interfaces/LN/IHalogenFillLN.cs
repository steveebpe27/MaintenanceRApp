using Mantenimiento.Abstracciones.DTO;

namespace Mantenimiento.Abstracciones.Interfaces.LN
{
    public interface IHalogenFillLN
    {
        List<HalogenFillItemDto> Listar();
    }
}