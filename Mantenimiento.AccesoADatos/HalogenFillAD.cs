using Mantenimiento.Abstracciones.DTO;
using Mantenimiento.Abstracciones.Interfaces.AD;

namespace Mantenimiento.AccesoADatos
{
    public class HalogenFillAD : IHalogenFillAD
    {
        public List<HalogenFillItemDto> Listar()
        {
            // Mock para arrancar: luego esto va a SQL Server con EF Core o ADO.NET
            return new List<HalogenFillItemDto>
            {
                new HalogenFillItemDto{ Id=1, Nombre="Equipo A", Estado="Activo" },
                new HalogenFillItemDto{ Id=2, Nombre="Equipo B", Estado="Pendiente" },
            };
        }
    }
}