using BWTSistemaGestion.Data;
using BWTSistemaGestion.Models.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace BWTSistemaGestion.Controllers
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
                .Include(u => u.Empresa)
                .OrderBy(u => u.Empresa.Nombre)
                .ThenBy(u => u.Activo ? 0 : 1)  // activas primero
                .ThenBy(u => u.Nombre)
                .ToListAsync();

            return View(ubicaciones);
        }

        // GET: Ubicaciones/Create
        public IActionResult Create()
        {
            ViewBag.Empresas = new SelectList(
                _context.Empresas.Where(e => e.Activo).OrderBy(e => e.Nombre),
                "Id", "Nombre", EmpresaActualId);
            return View();
        }

        // POST: Ubicaciones/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Nombre,EmpresaId,Activo")] Ubicacion ubicacion)
        {
            ModelState.Remove("Empresa");
            ModelState.Remove("Equipos");
            ModelState.Remove("Impresoras");
            ModelState.Remove("Servidores");

            if (ModelState.IsValid)
            {
                _context.Add(ubicacion);
                await _context.SaveChangesAsync();
                TempData["Exito"] = $"Ubicación \"{ubicacion.Nombre}\" creada correctamente.";
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Empresas = new SelectList(
                _context.Empresas.Where(e => e.Activo).OrderBy(e => e.Nombre),
                "Id", "Nombre", ubicacion.EmpresaId);
            return View(ubicacion);
        }

        // GET: Ubicaciones/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var ubicacion = await _context.Ubicaciones.FindAsync(id);
            if (ubicacion == null) return NotFound();

            ViewBag.Empresas = new SelectList(
                _context.Empresas.Where(e => e.Activo).OrderBy(e => e.Nombre),
                "Id", "Nombre", ubicacion.EmpresaId);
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

            ViewBag.Empresas = new SelectList(
                _context.Empresas.Where(e => e.Activo).OrderBy(e => e.Nombre),
                "Id", "Nombre", ubicacion.EmpresaId);
            return View(ubicacion);
        }

        // POST: Ubicaciones/ToggleActivo/5  (dar de alta/baja sin eliminar)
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
                .Include(u => u.Empresa)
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

            // No eliminar si tiene equipos/impresoras/servidores asignados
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
