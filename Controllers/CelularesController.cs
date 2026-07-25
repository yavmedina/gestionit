using GestionIT.Data;
using GestionIT.Models.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace GestionIT.Controllers
{
    public class CelularesController : BaseController
    {
        public CelularesController(ApplicationDbContext context) : base(context)
        {
        }

        // GET: Celulares
        public async Task<IActionResult> Index()
        {
            var celulares = await _context.Celulares
                .Include(c => c.Usuario)
                    .ThenInclude(u => u!.Sector)
                .OrderBy(c => c.Activo ? 0 : 1)
                .ThenBy(c => c.Usuario != null ? c.Usuario.NombreCompleto : "zz")
                .ToListAsync();

            return View(celulares);
        }

        // GET: Celulares/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var celular = await _context.Celulares
                .Include(c => c.Usuario)
                    .ThenInclude(u => u!.Sector)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (celular == null) return NotFound();
            return View(celular);
        }

        // GET: Celulares/Create
        public IActionResult Create()
        {
            CargarDropdowns();
            return View();
        }

        // POST: Celulares/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Numero,Operadora,UsuarioId,FechaAsignacion,Activo")] Celular celular)
        {
            ModelState.Remove("Usuario");
            if (celular.UsuarioId == 0) celular.UsuarioId = null;

            if (ModelState.IsValid)
            {
                _context.Add(celular);
                await _context.SaveChangesAsync();
                TempData["Exito"] = $"Celular {celular.Numero} registrado correctamente.";
                return RedirectToAction(nameof(Index));
            }

            CargarDropdowns(celular.UsuarioId);
            return View(celular);
        }

        // GET: Celulares/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var celular = await _context.Celulares.FindAsync(id);
            if (celular == null) return NotFound();

            CargarDropdowns(celular.UsuarioId);
            return View(celular);
        }

        // POST: Celulares/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Numero,Operadora,UsuarioId,FechaAsignacion,FechaBaja,Activo")] Celular celular)
        {
            if (id != celular.Id) return NotFound();

            ModelState.Remove("Usuario");
            if (celular.UsuarioId == 0) celular.UsuarioId = null;

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(celular);
                    await _context.SaveChangesAsync();
                    TempData["Exito"] = $"Celular {celular.Numero} actualizado correctamente.";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Celulares.Any(c => c.Id == celular.Id)) return NotFound();
                    throw;
                }
                return RedirectToAction(nameof(Index));
            }

            CargarDropdowns(celular.UsuarioId);
            return View(celular);
        }

        // GET: Celulares/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var celular = await _context.Celulares
                .Include(c => c.Usuario)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (celular == null) return NotFound();
            return View(celular);
        }

        // POST: Celulares/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var celular = await _context.Celulares.FindAsync(id);
            if (celular != null)
            {
                _context.Celulares.Remove(celular);
                await _context.SaveChangesAsync();
                TempData["Exito"] = $"Celular {celular.Numero} eliminado.";
            }
            return RedirectToAction(nameof(Index));
        }

        private void CargarDropdowns(int? usuarioId = null)
        {
            ViewBag.Usuarios = new SelectList(
                _context.Usuarios
                    .Where(u => u.FechaBaja == null)
                    .OrderBy(u => u.NombreCompleto),
                "Id", "NombreCompleto", usuarioId);
        }
    }
}
