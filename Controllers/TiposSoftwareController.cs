using GestionIT.Data;
using GestionIT.Models.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GestionIT.Controllers
{
    public class TiposSoftwareController : BaseController
    {
        public TiposSoftwareController(ApplicationDbContext context) : base(context)
        {
        }

        // GET: TiposSoftware
        public async Task<IActionResult> Index()
        {
            var tipos = await _context.TiposSoftware
                .OrderBy(t => t.Activo ? 0 : 1)
                .ThenBy(t => t.Nombre)
                .ToListAsync();
            return View(tipos);
        }

        // GET: TiposSoftware/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: TiposSoftware/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Nombre,Activo")] TipoSoftware tipo)
        {
            ModelState.Remove("Licencias");
            if (ModelState.IsValid)
            {
                _context.Add(tipo);
                await _context.SaveChangesAsync();
                TempData["Exito"] = $"\"{tipo.Nombre}\" agregado correctamente.";
                return RedirectToAction(nameof(Index));
            }
            return View(tipo);
        }

        // GET: TiposSoftware/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var tipo = await _context.TiposSoftware.FindAsync(id);
            if (tipo == null) return NotFound();
            return View(tipo);
        }

        // POST: TiposSoftware/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Nombre,Activo")] TipoSoftware tipo)
        {
            if (id != tipo.Id) return NotFound();
            ModelState.Remove("Licencias");
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(tipo);
                    await _context.SaveChangesAsync();
                    TempData["Exito"] = $"\"{tipo.Nombre}\" actualizado correctamente.";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.TiposSoftware.Any(t => t.Id == tipo.Id)) return NotFound();
                    throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(tipo);
        }

        // POST: TiposSoftware/ToggleActivo/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleActivo(int id)
        {
            var tipo = await _context.TiposSoftware.FindAsync(id);
            if (tipo == null) return NotFound();
            tipo.Activo = !tipo.Activo;
            await _context.SaveChangesAsync();
            TempData["Exito"] = $"\"{tipo.Nombre}\" {(tipo.Activo ? "activado" : "desactivado")}.";
            return RedirectToAction(nameof(Index));
        }

        // GET: TiposSoftware/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var tipo = await _context.TiposSoftware
                .Include(t => t.Licencias)
                .FirstOrDefaultAsync(t => t.Id == id);
            if (tipo == null) return NotFound();
            return View(tipo);
        }

        // POST: TiposSoftware/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var tipo = await _context.TiposSoftware
                .Include(t => t.Licencias)
                .FirstOrDefaultAsync(t => t.Id == id);

            if (tipo != null)
            {
                if (tipo.Licencias.Any())
                {
                    TempData["Error"] = $"No se puede eliminar \"{tipo.Nombre}\" porque tiene licencias asociadas. Desactivalo en su lugar.";
                    return RedirectToAction(nameof(Index));
                }
                _context.TiposSoftware.Remove(tipo);
                await _context.SaveChangesAsync();
                TempData["Exito"] = $"\"{tipo.Nombre}\" eliminado.";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
