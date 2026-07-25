using GestionIT.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace GestionIT.Controllers
{
    public class BaseController : Controller
    {
        protected readonly ApplicationDbContext _context;

        // ──────────────────────────────────────────────────────────────────
        // CONFIGURACIÓN DE EMPRESA
        // Cambiá este valor según el servidor donde se despliega:
        //   1 = BWT
        //   2 = Andemira
        // ──────────────────────────────────────────────────────────────────
        protected const int EmpresaActualId = 1;  // BWT
        // protected const int EmpresaActualId = 2;  // Andemira

        public BaseController(ApplicationDbContext context)
        {
            _context = context;
        }

        public override void OnActionExecuting(ActionExecutingContext context)
        {
            base.OnActionExecuting(context);
            ViewBag.EmpresaActual = EmpresaActualId;
        }
    }
}
