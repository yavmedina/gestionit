using BWTSistemaGestion.Data;
using BWTSistemaGestion.Models.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace BWTSistemaGestion.Controllers
{
    public class EquiposController : BaseController
    {
        public EquiposController(ApplicationDbContext context) : base(context)
        {
        }

        // GET: Equipos
        public async Task<IActionResult> Index()
        {
            var equipos = await _context.Equipos
                .Where(e => e.EmpresaId == EmpresaActualId)
                .Include(e => e.Empresa)
                .Include(e => e.Ubicacion)
                .Include(e => e.Proveedor)
                .OrderBy(e => e.Nombre)
                .ToListAsync();

            return View(equipos);
        }

        // GET: Equipos/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var equipo = await _context.Equipos
                .Include(e => e.Empresa)
                .Include(e => e.Ubicacion)
                .Include(e => e.Proveedor)
                .Include(e => e.EquipoLicencias)
                    .ThenInclude(el => el.Licencia)
                        .ThenInclude(l => l.TipoSoftware)
                .FirstOrDefaultAsync(e => e.Id == id);

            if (equipo == null) return NotFound();

            return View(equipo);
        }

        // GET: Equipos/Create
        public IActionResult Create()
        {
            CargarDropdowns();
            return View();
        }

        // POST: Equipos/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Nombre,EtiquetaInterna,Usuario1,Usuario2,UbicacionId,EmpresaId,Marca,Modelo,NumeroSerie,MacWifi,Procesador,Ram,Disco,BackupAzure,ProveedorId,FechaCompra,Observaciones")] Equipo equipo)
        {
            // Limpiar propiedades de navegación que no vienen del form
            ModelState.Remove("ProveedorId");
            ModelState.Remove("Proveedor");
            ModelState.Remove("Ubicacion");
            ModelState.Remove("Empresa");
            ModelState.Remove("EquipoLicencias");
            if (equipo.ProveedorId == 0) equipo.ProveedorId = null;

            if (ModelState.IsValid)
            {
                equipo.FechaCreacion = DateTime.Now;
                equipo.FechaModificacion = DateTime.Now;
                _context.Add(equipo);
                await _context.SaveChangesAsync();
                TempData["Exito"] = $"Equipo \"{equipo.Nombre}\" creado correctamente.";
                return RedirectToAction(nameof(Index));
            }

            CargarDropdowns(equipo.EmpresaId, equipo.UbicacionId, equipo.ProveedorId);
            return View(equipo);
        }

        // GET: Equipos/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var equipo = await _context.Equipos.FindAsync(id);
            if (equipo == null) return NotFound();

            CargarDropdowns(equipo.EmpresaId, equipo.UbicacionId, equipo.ProveedorId);
            return View(equipo);
        }

        // POST: Equipos/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Nombre,EtiquetaInterna,Usuario1,Usuario2,UbicacionId,EmpresaId,Marca,Modelo,NumeroSerie,MacWifi,Procesador,Ram,Disco,BackupAzure,ProveedorId,FechaCompra,Observaciones,FechaCreacion")] Equipo equipo)
        {
            if (id != equipo.Id) return NotFound();

            ModelState.Remove("ProveedorId");
            ModelState.Remove("Proveedor");
            ModelState.Remove("Ubicacion");
            ModelState.Remove("Empresa");
            ModelState.Remove("EquipoLicencias");
            if (equipo.ProveedorId == 0) equipo.ProveedorId = null;

            if (ModelState.IsValid)
            {
                try
                {
                    equipo.FechaModificacion = DateTime.Now;
                    _context.Update(equipo);
                    await _context.SaveChangesAsync();
                    TempData["Exito"] = $"Equipo \"{equipo.Nombre}\" actualizado correctamente.";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!EquipoExists(equipo.Id)) return NotFound();
                    throw;
                }
                return RedirectToAction(nameof(Index));
            }

            CargarDropdowns(equipo.EmpresaId, equipo.UbicacionId, equipo.ProveedorId);
            return View(equipo);
        }

        // GET: Equipos/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var equipo = await _context.Equipos
                .Include(e => e.Empresa)
                .Include(e => e.Ubicacion)
                .FirstOrDefaultAsync(e => e.Id == id);

            if (equipo == null) return NotFound();

            return View(equipo);
        }

        // POST: Equipos/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var equipo = await _context.Equipos.FindAsync(id);
            if (equipo != null)
            {
                _context.Equipos.Remove(equipo);
                await _context.SaveChangesAsync();
                TempData["Exito"] = $"Equipo \"{equipo.Nombre}\" eliminado correctamente.";
            }
            return RedirectToAction(nameof(Index));
        }

        // GET: Equipos/GetUbicacionesPorEmpresa (AJAX)
        public async Task<IActionResult> GetUbicacionesPorEmpresa(int empresaId)
        {
            var ubicaciones = await _context.Ubicaciones
                .Where(u => u.EmpresaId == empresaId && u.Activo)
                .OrderBy(u => u.Nombre)
                .Select(u => new { u.Id, u.Nombre })
                .ToListAsync();

            return Json(ubicaciones);
        }

        // ── Helpers ───────────────────────────────────────────────────────────

        private bool EquipoExists(int id) =>
            _context.Equipos.Any(e => e.Id == id);

        private void CargarDropdowns(int? empresaId = null, int? ubicacionId = null, int? proveedorId = null)
        {
            ViewBag.Empresas = new SelectList(
                _context.Empresas.Where(e => e.Activo).OrderBy(e => e.Nombre),
                "Id", "Nombre", empresaId);

            // Si hay empresa seleccionada, filtra ubicaciones; si no, carga todas activas
            var ubicaciones = empresaId.HasValue
                ? _context.Ubicaciones.Where(u => u.EmpresaId == empresaId && u.Activo).OrderBy(u => u.Nombre)
                : _context.Ubicaciones.Where(u => u.Activo).OrderBy(u => u.Nombre);

            ViewBag.Ubicaciones = new SelectList(ubicaciones, "Id", "Nombre", ubicacionId);

            ViewBag.Proveedores = new SelectList(
                _context.Proveedores.Where(p => p.Activo).OrderBy(p => p.Nombre),
                "Id", "Nombre", proveedorId);
        }
    }
}
