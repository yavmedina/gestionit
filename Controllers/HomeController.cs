using GestionIT.Data;
using GestionIT.Models.Enums;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GestionIT.Controllers
{
    public class HomeController : BaseController
    {
        public HomeController(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<IActionResult> Index()
        {
            // Fila 1
            ViewBag.UsuariosActivos = await _context.Usuarios
                .CountAsync(u => u.Estado == EstadoUsuario.Activo);
            ViewBag.UsuariosTransicion = await _context.Usuarios
                .CountAsync(u => u.Estado == EstadoUsuario.Transicion);
            ViewBag.UsuariosVPN = await _context.UsuariosVPN
                .CountAsync(u => u.FechaBaja == null);

            // Fila 2
            ViewBag.TotalEquipos = await _context.Equipos.CountAsync();
            ViewBag.TotalImpresoras = await _context.Impresoras.CountAsync();
            ViewBag.TotalCelulares = await _context.Celulares.CountAsync(c => c.Activo);
            ViewBag.LicenciasLibres = await _context.Licencias
                .CountAsync(l => l.Estado == EstadoLicencia.Libre);

            // Alertas de licencias
            var hoy = DateTime.Today;
            var licenciasVencimiento = await _context.Licencias
                .Include(l => l.TipoSoftware)
                .Include(l => l.Equipo)
                .Where(l => l.FechaVencimiento.HasValue &&
                            l.FechaVencimiento.Value >= hoy &&
                            l.Estado != EstadoLicencia.Libre)
                .OrderBy(l => l.FechaVencimiento)
                .ToListAsync();

            ViewBag.LicenciasVencimiento = licenciasVencimiento;

            return View();
        }
    }
}
