using GestionIT.Data;
using GestionIT.Models.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GestionIT.Controllers
{
    public class ProveedoresController : BaseController
    {
        public ProveedoresController(ApplicationDbContext context) : base(context)
        {
        }

        // GET: Proveedores
        public async Task<IActionResult> Index()
        {
            var proveedores = await _context.Proveedores
                .OrderBy(p => p.Activo ? 0 : 1)
                .ThenBy(p => p.Nombre)
                .ToListAsync();
            return View(proveedores);
        }

        // GET: Proveedores/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Proveedores/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Nombre,Contacto,Telefono,Email,Activo")] Proveedor proveedor)
        {
            ModelState.Remove("Licencias");
            ModelState.Remove("Equipos");

            if (ModelState.IsValid)
            {
                _context.Add(proveedor);
                await _context.SaveChangesAsync();
                TempData["Exito"] = $"Proveedor \"{proveedor.Nombre}\" creado correctamente.";
                return RedirectToAction(nameof(Index));
            }
            return View(proveedor);
        }

        // GET: Proveedores/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var proveedor = await _context.Proveedores.FindAsync(id);
            if (proveedor == null) return NotFound();
            return View(proveedor);
        }

        // POST: Proveedores/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Nombre,Contacto,Telefono,Email,Activo")] Proveedor proveedor)
        {
            if (id != proveedor.Id) return NotFound();

            ModelState.Remove("Licencias");
            ModelState.Remove("Equipos");

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(proveedor);
                    await _context.SaveChangesAsync();
                    TempData["Exito"] = $"Proveedor \"{proveedor.Nombre}\" actualizado correctamente.";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Proveedores.Any(p => p.Id == proveedor.Id)) return NotFound();
                    throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(proveedor);
        }

        // GET: Proveedores/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var proveedor = await _context.Proveedores
                .Include(p => p.Equipos)
                .Include(p => p.Licencias)
                .FirstOrDefaultAsync(p => p.Id == id);
            if (proveedor == null) return NotFound();
            return View(proveedor);
        }

        // POST: Proveedores/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var proveedor = await _context.Proveedores
                .Include(p => p.Equipos)
                .Include(p => p.Licencias)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (proveedor != null)
            {
                if (proveedor.Equipos.Any() || proveedor.Licencias.Any())
                {
                    TempData["Error"] = $"No se puede eliminar \"{proveedor.Nombre}\" porque tiene equipos o licencias asociados.";
                    return RedirectToAction(nameof(Index));
                }
                _context.Proveedores.Remove(proveedor);
                await _context.SaveChangesAsync();
                TempData["Exito"] = $"Proveedor \"{proveedor.Nombre}\" eliminado.";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
