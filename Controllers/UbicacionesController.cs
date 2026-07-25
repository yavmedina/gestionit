using GestionIT.Data;
using GestionIT.Models.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GestionIT.Controllers
{
    public class UbicacionesController : BaseController
    {
        public UbicacionesController(ApplicationDbContext context) : base(context)
        {
        }

        // GET: Ubicaciones
        public async Task<IActionResult> Index()
        {
            var ubicaciones = await _context.Ubicaciones
                .Where(u => u.EmpresaId == EmpresaActualId)
                .OrderBy(u => u.Activo ? 0 : 1)
                .ThenBy(u => u.Nombre)
                .ToListAsync();

            return View(ubicaciones);
        }

        // GET: Ubicaciones/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Ubicaciones/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Nombre,Activo")] Ubicacion ubicacion)
        {
            ModelState.Remove("Empresa");
            ModelState.Remove("Equipos");
            ModelState.Remove("Impresoras");
            ModelState.Remove("Servidores");

            if (ModelState.IsValid)
            {
                ubicacion.EmpresaId = EmpresaActualId;
                _context.Add(ubicacion);
                await _context.SaveChangesAsync();
                TempData["Exito"] = $"Ubicación \"{ubicacion.Nombre}\" creada correctamente.";
                return RedirectToAction(nameof(Index));
            }

            return View(ubicacion);
        }

        // GET: Ubicaciones/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var ubicacion = await _context.Ubicaciones.FindAsync(id);
            if (ubicacion == null) return NotFound();

            return View(ubicacion);
        }

        // POST: Ubicaciones/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Nombre,EmpresaId,Activo")] Ubicacion ubicacion)
        {
            if (id != ubicacion.Id) return NotFound();

            ModelState.Remove("Empresa");
            ModelState.Remove("Equipos");
            ModelState.Remove("Impresoras");
            ModelState.Remove("Servidores");

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(ubicacion);
                    await _context.SaveChangesAsync();
                    TempData["Exito"] = $"Ubicación \"{ubicacion.Nombre}\" actualizada correctamente.";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Ubicaciones.Any(u => u.Id == ubicacion.Id)) return NotFound();
                    throw;
                }
                return RedirectToAction(nameof(Index));
            }

            return View(ubicacion);
        }

        // POST: Ubicaciones/ToggleActivo/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleActivo(int id)
        {
            var ubicacion = await _context.Ubicaciones.FindAsync(id);
            if (ubicacion == null) return NotFound();

            ubicacion.Activo = !ubicacion.Activo;
            await _context.SaveChangesAsync();

            var estado = ubicacion.Activo ? "activada" : "dada de baja";
            TempData["Exito"] = $"Ubicación \"{ubicacion.Nombre}\" {estado}.";
            return RedirectToAction(nameof(Index));
        }

        // GET: Ubicaciones/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var ubicacion = await _context.Ubicaciones
                .Include(u => u.Equipos)
                .Include(u => u.Impresoras)
                .Include(u => u.Servidores)
                .FirstOrDefaultAsync(u => u.Id == id);

            if (ubicacion == null) return NotFound();

            return View(ubicacion);
        }

        // POST: Ubicaciones/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var ubicacion = await _context.Ubicaciones
                .Include(u => u.Equipos)
                .Include(u => u.Impresoras)
                .Include(u => u.Servidores)
                .FirstOrDefaultAsync(u => u.Id == id);

            if (ubicacion == null) return NotFound();

            if (ubicacion.Equipos.Any() || ubicacion.Impresoras.Any() || ubicacion.Servidores.Any())
            {
                TempData["Error"] = $"No se puede eliminar \"{ubicacion.Nombre}\" porque tiene equipos o dispositivos asignados. Dala de baja en su lugar.";
                return RedirectToAction(nameof(Index));
            }

            _context.Ubicaciones.Remove(ubicacion);
            await _context.SaveChangesAsync();
            TempData["Exito"] = $"Ubicación \"{ubicacion.Nombre}\" eliminada.";
            return RedirectToAction(nameof(Index));
        }
    }
}
