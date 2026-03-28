using BWTSistemaGestion.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace BWTSistemaGestion.Controllers
{
    /// <summary>
    /// Todos los controllers heredan de este.
    /// Gestiona la empresa actualmente seleccionada (BWT=1 / Andemira=2).
    /// </summary>
    public class BaseController : Controller
    {
        protected readonly ApplicationDbContext _context;

        public BaseController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ID de la empresa actualmente seleccionada
        protected int EmpresaActualId => ObtenerEmpresaId();

        public override void OnActionExecuting(ActionExecutingContext context)
        {
            base.OnActionExecuting(context);

            // Pasar el ID al ViewBag para que el Layout lo use
            ViewBag.EmpresaActual = EmpresaActualId;
        }

        private int ObtenerEmpresaId()
        {
            // 1. Viene por query string (cuando se hace click en el selector)
            if (Request.Query.TryGetValue("empresaId", out var qsVal) &&
                int.TryParse(qsVal, out int qsId) && (qsId == 1 || qsId == 2))
            {
                // Guardarlo en la sesión
                HttpContext.Session.SetInt32("EmpresaId", qsId);
                return qsId;
            }

            // 2. Viene de la sesión
            var sessionVal = HttpContext.Session.GetInt32("EmpresaId");
            if (sessionVal.HasValue) return sessionVal.Value;

            // 3. Default: BWT (Id=1)
            return 1;
        }
    }
}
