using BWTSistemaGestion.Data;
using BWTSistemaGestion.Models.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace BWTSistemaGestion.Controllers
{
    public class ImpresorasController : BaseController
    {
        public ImpresorasController(ApplicationDbContext context) : base(context)
        {
        }

        // GET: Impresoras
        public async Task<IActionResult> Index()
        {
            var impresoras = await _context.Impresoras
                .Where(i => i.EmpresaId == EmpresaActualId)
                .Include(i => i.Ubicacion)
                .Include(i => i.Empresa)
                .OrderBy(i => i.Ubicacion.Nombre)
                .ThenBy(i => i.Nombre)
                .ToListAsync();

            return View(impresoras);
        }

        // GET: Impresoras/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var impresora = await _context.Impresoras
                .Include(i => i.Ubicacion)
                .Include(i => i.Empresa)
                .FirstOrDefaultAsync(i => i.Id == id);

            if (impresora == null) return NotFound();

            return View(impresora);
        }

        // GET: Impresoras/Create
        public IActionResult Create()
        {
            CargarDropdowns();
            return View();
        }

        // POST: Impresoras/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Nombre,Marca,Modelo,Ip,Mac,TonerCompatible,UbicacionId,EmpresaId,UsuarioWeb,PasswordWeb")] Impresora impresora)
        {
            ModelState.Remove("Ubicacion");
            ModelState.Remove("Empresa");

            if (ModelState.IsValid)
            {
                impresora.FechaCreacion = DateTime.Now;
                impresora.FechaModificacion = DateTime.Now;
                _context.Add(impresora);
                await _context.SaveChangesAsync();
                TempData["Exito"] = $"Impresora \"{impresora.Nombre}\" creada correctamente.";
                return RedirectToAction(nameof(Index));
            }

            CargarDropdowns(impresora.EmpresaId, impresora.UbicacionId);
            return View(impresora);
        }

        // GET: Impresoras/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var impresora = await _context.Impresoras.FindAsync(id);
            if (impresora == null) return NotFound();

            CargarDropdowns(impresora.EmpresaId, impresora.UbicacionId);
            return View(impresora);
        }

        // POST: Impresoras/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Nombre,Marca,Modelo,Ip,Mac,TonerCompatible,UbicacionId,EmpresaId,UsuarioWeb,PasswordWeb,FechaCreacion")] Impresora impresora)
        {
            if (id != impresora.Id) return NotFound();

            ModelState.Remove("Ubicacion");
            ModelState.Remove("Empresa");

            if (ModelState.IsValid)
            {
                try
                {
                    impresora.FechaModificacion = DateTime.Now;
                    _context.Update(impresora);
                    await _context.SaveChangesAsync();
                    TempData["Exito"] = $"Impresora \"{impresora.Nombre}\" actualizada correctamente.";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Impresoras.Any(i => i.Id == impresora.Id)) return NotFound();
                    throw;
                }
                return RedirectToAction(nameof(Index));
            }

            CargarDropdowns(impresora.EmpresaId, impresora.UbicacionId);
            return View(impresora);
        }

        // GET: Impresoras/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var impresora = await _context.Impresoras
                .Include(i => i.Ubicacion)
                .Include(i => i.Empresa)
                .FirstOrDefaultAsync(i => i.Id == id);

            if (impresora == null) return NotFound();

            return View(impresora);
        }

        // POST: Impresoras/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var impresora = await _context.Impresoras.FindAsync(id);
            if (impresora != null)
            {
                _context.Impresoras.Remove(impresora);
                await _context.SaveChangesAsync();
                TempData["Exito"] = $"Impresora \"{impresora.Nombre}\" eliminada correctamente.";
            }
            return RedirectToAction(nameof(Index));
        }

        private void CargarDropdowns(int? empresaId = null, int? ubicacionId = null)
        {
            ViewBag.Empresas = new SelectList(
                _context.Empresas.Where(e => e.Activo).OrderBy(e => e.Nombre),
                "Id", "Nombre", empresaId ?? EmpresaActualId);

            var ubicaciones = (empresaId ?? EmpresaActualId) > 0
                ? _context.Ubicaciones.Where(u => u.EmpresaId == (empresaId ?? EmpresaActualId) && u.Activo).OrderBy(u => u.Nombre)
                : _context.Ubicaciones.Where(u => u.Activo).OrderBy(u => u.Nombre);

            ViewBag.Ubicaciones = new SelectList(ubicaciones, "Id", "Nombre", ubicacionId);
        }
    }
}
