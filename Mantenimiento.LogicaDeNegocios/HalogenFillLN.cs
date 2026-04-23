using Mantenimiento.Abstracciones.DTO;
using Mantenimiento.Abstracciones.Interfaces.AD;
using Mantenimiento.Abstracciones.Interfaces.LN;

namespace Mantenimiento.LogicaDeNegocios
{
    public class HalogenFillLN : IHalogenFillLN
    {
        private readonly IHalogenFillAD _ad;

        public HalogenFillLN(IHalogenFillAD ad)
        {
            _ad = ad;
        }

        public List<HalogenFillItemDto> Listar()
        {
            // Aquí irían reglas de negocio/validaciones
            return _ad.Listar();
        }
    }
}