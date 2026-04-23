using Microsoft.AspNetCore.Mvc;
using Mantenimiento.Abstracciones.Interfaces.LN;

namespace Mantenimiento.UI.Controllers
{
    public class HalogenFillController : Controller
    {
        private readonly IHalogenFillLN _ln;

        public HalogenFillController(IHalogenFillLN ln)
        {
            _ln = ln;
        }

        [HttpGet]
        public IActionResult Index()
        {
            var data = _ln.Listar();
            return View(data);
        }
    }
}