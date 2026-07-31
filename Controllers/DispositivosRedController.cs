using GestionIT.Data;
using GestionIT.Models.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace GestionIT.Controllers
{
    public class DispositivosRedController : BaseController
    {
        public DispositivosRedController(ApplicationDbContext context) : base(context)
        {
        }

        // GET: DispositivosRed
        public async Task<IActionResult> Index()
        {
            var dispositivos = await _context.DispositivosRed
                .Include(d => d.Ubicacion)
                .OrderBy(d => d.Tipo)
                .ThenBy(d => d.Nombre)
                .ToListAsync();
            return View(dispositivos);
        }

        // GET: DispositivosRed/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();
            var d = await _context.DispositivosRed
                .Include(d => d.Ubicacion)
                .FirstOrDefaultAsync(d => d.Id == id);
            if (d == null) return NotFound();
            return View(d);
        }

        // GET: DispositivosRed/Create
        public IActionResult Create()
        {
            CargarDropdowns();
            return View();
        }

        // POST: DispositivosRed/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Nombre,Tipo,Modelo,IP,Usuario,Password,NumeroSerie,UbicacionId")] DispositivoRed dispositivo)
        {
            ModelState.Remove("Ubicacion");
            if (dispositivo.UbicacionId == 0) dispositivo.UbicacionId = null;

            if (ModelState.IsValid)
            {
                _context.Add(dispositivo);
                await _context.SaveChangesAsync();
                TempData["Exito"] = $"\"{dispositivo.Nombre}\" agregado correctamente.";
                return RedirectToAction(nameof(Index));
            }
            CargarDropdowns(dispositivo.UbicacionId);
            return View(dispositivo);
        }

        // GET: DispositivosRed/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var d = await _context.DispositivosRed.FindAsync(id);
            if (d == null) return NotFound();
            CargarDropdowns(d.UbicacionId);
            return View(d);
        }

        // POST: DispositivosRed/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Nombre,Tipo,Modelo,IP,Usuario,Password,NumeroSerie,UbicacionId")] DispositivoRed dispositivo)
        {
            if (id != dispositivo.Id) return NotFound();
            ModelState.Remove("Ubicacion");
            if (dispositivo.UbicacionId == 0) dispositivo.UbicacionId = null;

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(dispositivo);
                    await _context.SaveChangesAsync();
                    TempData["Exito"] = $"\"{dispositivo.Nombre}\" actualizado correctamente.";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.DispositivosRed.Any(d => d.Id == dispositivo.Id)) return NotFound();
                    throw;
                }
                return RedirectToAction(nameof(Index));
            }
            CargarDropdowns(dispositivo.UbicacionId);
            return View(dispositivo);
        }

        // GET: DispositivosRed/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var d = await _context.DispositivosRed
                .Include(d => d.Ubicacion)
                .FirstOrDefaultAsync(d => d.Id == id);
            if (d == null) return NotFound();
            return View(d);
        }

        // POST: DispositivosRed/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var d = await _context.DispositivosRed.FindAsync(id);
            if (d != null)
            {
                _context.DispositivosRed.Remove(d);
                await _context.SaveChangesAsync();
                TempData["Exito"] = $"\"{d.Nombre}\" eliminado.";
            }
            return RedirectToAction(nameof(Index));
        }

        private void CargarDropdowns(int? ubicacionId = null)
        {
            ViewBag.Ubicaciones = new SelectList(
                _context.Ubicaciones
                    .Where(u => u.EmpresaId == EmpresaActualId && u.Activo)
                    .OrderBy(u => u.Nombre),
                "Id", "Nombre", ubicacionId);
        }
    }
}
