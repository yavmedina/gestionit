using GestionIT.Data;
using GestionIT.Models.Entities;
using GestionIT.Models.Enums;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace GestionIT.Controllers
{
    public class LicenciasController : BaseController
    {
        public LicenciasController(ApplicationDbContext context) : base(context)
        {
        }

        // GET: Licencias
        public async Task<IActionResult> Index()
        {
            var licencias = await _context.Licencias
                .Include(l => l.TipoSoftware)
                .Include(l => l.Proveedor)
                .Include(l => l.Equipo)
                .Include(l => l.EquipoLicencias)
                .OrderBy(l => l.Estado)
                .ThenBy(l => l.TipoSoftware.Nombre)
                .ToListAsync();

            return View(licencias);
        }

        // GET: Licencias/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var licencia = await _context.Licencias
                .Include(l => l.TipoSoftware)
                .Include(l => l.Proveedor)
                .Include(l => l.Equipo)
                    .ThenInclude(e => e!.Usuario)
                .Include(l => l.EquipoLicencias.Where(el => el.Activo))
                    .ThenInclude(el => el.Equipo)
                        .ThenInclude(e => e.Usuario)
                .Include(l => l.EquipoLicencias.Where(el => el.Activo))
                    .ThenInclude(el => el.Equipo)
                        .ThenInclude(e => e.Ubicacion)
                .FirstOrDefaultAsync(l => l.Id == id);

            if (licencia == null) return NotFound();

            // Para el modal: todos los equipos con si tienen o no la licencia
            var equiposAsignadosIds = licencia.EquipoLicencias
                .Where(el => el.Activo)
                .Select(el => el.EquipoId)
                .ToHashSet();

            var todosEquipos = await _context.Equipos
                .Include(e => e.Usuario)
                .Include(e => e.Ubicacion)
                .OrderBy(e => e.Nombre)
                .ToListAsync();

            ViewBag.TodosEquipos = todosEquipos;
            ViewBag.EquiposAsignadosIds = equiposAsignadosIds;

            return View(licencia);
        }

        // POST: Licencias/GuardarAsignaciones
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> GuardarAsignaciones(int licenciaId, List<int> equiposSeleccionados)
        {
            var licencia = await _context.Licencias
                .Include(l => l.EquipoLicencias)
                .FirstOrDefaultAsync(l => l.Id == licenciaId);

            if (licencia == null) return NotFound();

            // Validar que no supere la cantidad total
            if (licencia.CantidadTotal.HasValue && equiposSeleccionados.Count > licencia.CantidadTotal.Value)
            {
                TempData["Error"] = $"No podés asignar más de {licencia.CantidadTotal} equipos.";
                return RedirectToAction(nameof(Details), new { id = licenciaId });
            }

            // Desactivar todas las asignaciones actuales
            foreach (var el in licencia.EquipoLicencias)
            {
                el.Activo = false;
                el.FechaDesasignacion = DateTime.Now;
            }

            // Activar o crear las nuevas asignaciones
            foreach (var equipoId in equiposSeleccionados)
            {
                var existente = licencia.EquipoLicencias.FirstOrDefault(el => el.EquipoId == equipoId);
                if (existente != null)
                {
                    existente.Activo = true;
                    existente.FechaDesasignacion = null;
                }
                else
                {
                    licencia.EquipoLicencias.Add(new EquipoLicencia
                    {
                        EquipoId = equipoId,
                        LicenciaId = licenciaId,
                        FechaAsignacion = DateTime.Now,
                        Activo = true
                    });
                }
            }

            await _context.SaveChangesAsync();
            TempData["Exito"] = "Asignaciones actualizadas correctamente.";
            return RedirectToAction(nameof(Details), new { id = licenciaId });
        }

        // GET: Licencias/Create
        public IActionResult Create()
        {
            CargarDropdowns();
            return View();
        }

        // POST: Licencias/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("PedidoNumero,ProveedorId,FechaCompra,TipoSoftwareId,Version,ClaveSerial,TipoLicencia,FechaVencimiento,Estado,ReservadaPara,EquipoId,CantidadTotal")] Licencia licencia)
        {
            ModelState.Remove("TipoSoftware");
            ModelState.Remove("Proveedor");
            ModelState.Remove("Equipo");
            ModelState.Remove("EquipoLicencias");
            if (licencia.ProveedorId == 0) licencia.ProveedorId = null;
            if (licencia.EquipoId == 0) licencia.EquipoId = null;
            if (licencia.TipoLicencia == TipoLicencia.Perpetua) licencia.FechaVencimiento = null;
            if (licencia.CantidadTotal.HasValue) licencia.EquipoId = null;

            if (ModelState.IsValid)
            {
                licencia.FechaCreacion = DateTime.Now;
                licencia.FechaModificacion = DateTime.Now;
                _context.Add(licencia);
                await _context.SaveChangesAsync();
                TempData["Exito"] = "Licencia creada correctamente.";
                return RedirectToAction(nameof(Details), new { id = licencia.Id });
            }

            CargarDropdowns(licencia.TipoSoftwareId, licencia.ProveedorId, licencia.EquipoId);
            return View(licencia);
        }

        // GET: Licencias/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var licencia = await _context.Licencias.FindAsync(id);
            if (licencia == null) return NotFound();

            CargarDropdowns(licencia.TipoSoftwareId, licencia.ProveedorId, licencia.EquipoId);
            return View(licencia);
        }

        // POST: Licencias/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,PedidoNumero,ProveedorId,FechaCompra,TipoSoftwareId,Version,ClaveSerial,TipoLicencia,FechaVencimiento,Estado,ReservadaPara,EquipoId,CantidadTotal,FechaCreacion")] Licencia licencia)
        {
            if (id != licencia.Id) return NotFound();

            ModelState.Remove("TipoSoftware");
            ModelState.Remove("Proveedor");
            ModelState.Remove("Equipo");
            ModelState.Remove("EquipoLicencias");
            if (licencia.ProveedorId == 0) licencia.ProveedorId = null;
            if (licencia.EquipoId == 0) licencia.EquipoId = null;
            if (licencia.TipoLicencia == TipoLicencia.Perpetua) licencia.FechaVencimiento = null;
            if (licencia.CantidadTotal.HasValue) licencia.EquipoId = null;

            if (ModelState.IsValid)
            {
                try
                {
                    licencia.FechaModificacion = DateTime.Now;
                    _context.Update(licencia);
                    await _context.SaveChangesAsync();
                    TempData["Exito"] = "Licencia actualizada correctamente.";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Licencias.Any(l => l.Id == licencia.Id)) return NotFound();
                    throw;
                }
                return RedirectToAction(nameof(Details), new { id = licencia.Id });
            }

            CargarDropdowns(licencia.TipoSoftwareId, licencia.ProveedorId, licencia.EquipoId);
            return View(licencia);
        }

        // GET: Licencias/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var licencia = await _context.Licencias
                .Include(l => l.TipoSoftware)
                .Include(l => l.Equipo)
                .FirstOrDefaultAsync(l => l.Id == id);

            if (licencia == null) return NotFound();
            return View(licencia);
        }

        // POST: Licencias/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var licencia = await _context.Licencias.FindAsync(id);
            if (licencia != null)
            {
                _context.Licencias.Remove(licencia);
                await _context.SaveChangesAsync();
                TempData["Exito"] = "Licencia eliminada correctamente.";
            }
            return RedirectToAction(nameof(Index));
        }

        private void CargarDropdowns(int? tipoSoftwareId = null, int? proveedorId = null, int? equipoId = null)
        {
            ViewBag.TiposSoftware = new SelectList(
                _context.TiposSoftware.Where(t => t.Activo).OrderBy(t => t.Nombre),
                "Id", "Nombre", tipoSoftwareId);

            ViewBag.Proveedores = new SelectList(
                _context.Proveedores.Where(p => p.Activo).OrderBy(p => p.Nombre),
                "Id", "Nombre", proveedorId);

            ViewBag.Equipos = new SelectList(
                _context.Equipos.OrderBy(e => e.Nombre),
                "Id", "Nombre", equipoId);

            ViewBag.TiposLicencia = new SelectList(
                Enum.GetValues<TipoLicencia>().Select(t => new {
                    Value = t.ToString(),
                    Text = t == TipoLicencia.Perpetua ? "Perpetua" :
                           t == TipoLicencia.Suscripcion ? "Suscripción Individual" :
                           "Suscripción por Volumen"
                }),
                "Value", "Text");

            ViewBag.Estados = new SelectList(
                Enum.GetValues<EstadoLicencia>().Select(e => new { Value = e.ToString(), Text = e == EstadoLicencia.Libre ? "Libre" : e == EstadoLicencia.Asignada ? "Asignada" : "Reservada" }),
                "Value", "Text");
        }
    }
}
