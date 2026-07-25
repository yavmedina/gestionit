using GestionIT.Data;
using GestionIT.Models.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace GestionIT.Controllers
{
    public class UsuariosController : BaseController
    {
        public UsuariosController(ApplicationDbContext context) : base(context)
        {
        }

        // GET: Usuarios
        public async Task<IActionResult> Index()
        {
            var usuarios = await _context.Usuarios
                .Include(u => u.Sector)
                .Include(u => u.Equipos)
                .OrderBy(u => u.Sector.Nombre)
                .ThenBy(u => u.NombreCompleto)
                .ToListAsync();

            // Traer celulares activos para mostrar en la lista
            var celulares = await _context.Celulares
                .Where(c => c.Activo && c.UsuarioId != null)
                .ToListAsync();

            ViewBag.Celulares = celulares;

            return View(usuarios);
        }

        // GET: Usuarios/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var usuario = await _context.Usuarios
                .Include(u => u.Sector)
                .Include(u => u.Equipos)
                    .ThenInclude(e => e.Ubicacion)
                .FirstOrDefaultAsync(u => u.Id == id);

            if (usuario == null) return NotFound();

            var celular = await _context.Celulares
                .FirstOrDefaultAsync(c => c.UsuarioId == id && c.Activo);

            ViewBag.Celular = celular;

            return View(usuario);
        }

        // GET: Usuarios/Create
        public IActionResult Create()
        {
            CargarDropdowns();
            return View();
        }

        // POST: Usuarios/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("NombreCompleto,SectorId,FechaAlta")] Usuario usuario)
        {
            ModelState.Remove("Sector");
            ModelState.Remove("Equipos");

            if (ModelState.IsValid)
            {
                _context.Add(usuario);
                await _context.SaveChangesAsync();
                TempData["Exito"] = $"Usuario \"{usuario.NombreCompleto}\" creado correctamente.";
                return RedirectToAction(nameof(Index));
            }

            CargarDropdowns(usuario.SectorId);
            return View(usuario);
        }

        // GET: Usuarios/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var usuario = await _context.Usuarios.FindAsync(id);
            if (usuario == null) return NotFound();
            CargarDropdowns(usuario.SectorId);
            return View(usuario);
        }

        // POST: Usuarios/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,NombreCompleto,SectorId,FechaAlta,FechaBaja")] Usuario usuario)
        {
            if (id != usuario.Id) return NotFound();

            ModelState.Remove("Sector");
            ModelState.Remove("Equipos");

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(usuario);
                    await _context.SaveChangesAsync();
                    TempData["Exito"] = $"Usuario \"{usuario.NombreCompleto}\" actualizado correctamente.";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Usuarios.Any(u => u.Id == usuario.Id)) return NotFound();
                    throw;
                }
                return RedirectToAction(nameof(Index));
            }

            CargarDropdowns(usuario.SectorId);
            return View(usuario);
        }

        // GET: Usuarios/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var usuario = await _context.Usuarios
                .Include(u => u.Sector)
                .Include(u => u.Equipos)
                .FirstOrDefaultAsync(u => u.Id == id);

            if (usuario == null) return NotFound();
            return View(usuario);
        }

        // POST: Usuarios/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var usuario = await _context.Usuarios
                .Include(u => u.Equipos)
                .FirstOrDefaultAsync(u => u.Id == id);

            if (usuario != null)
            {
                if (usuario.Equipos.Any())
                {
                    TempData["Error"] = $"No se puede eliminar \"{usuario.NombreCompleto}\" porque tiene equipos asignados.";
                    return RedirectToAction(nameof(Index));
                }
                _context.Usuarios.Remove(usuario);
                await _context.SaveChangesAsync();
                TempData["Exito"] = $"Usuario \"{usuario.NombreCompleto}\" eliminado.";
            }
            return RedirectToAction(nameof(Index));
        }

        private void CargarDropdowns(int? sectorId = null)
        {
            ViewBag.Sectores = new SelectList(
                _context.Sectores.Where(s => s.Activo).OrderBy(s => s.Nombre),
                "Id", "Nombre", sectorId);
        }
    }
}
