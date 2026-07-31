using GestionIT.Data;
using GestionIT.Models.Entities;
using GestionIT.Models.Enums;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace GestionIT.Controllers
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
                .Include(e => e.Usuario)
                .Include(e => e.Usuario2)
                .Include(e => e.Ubicacion)
                .Include(e => e.Proveedor)
                .OrderBy(e => e.Ubicacion.Nombre)
                .ThenBy(e => e.Nombre)
                .ToListAsync();

            return View(equipos);
        }

        // GET: Equipos/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var equipo = await _context.Equipos
                .Include(e => e.Usuario)
                    .ThenInclude(u => u!.Sector)
                .Include(e => e.Usuario2)
                    .ThenInclude(u => u!.Sector)
                .Include(e => e.Ubicacion)
                .Include(e => e.Proveedor)
                .Include(e => e.EquipoLicencias.Where(el => el.Activo))
                    .ThenInclude(el => el.Licencia)
                        .ThenInclude(l => l.TipoSoftware)
                .Include(e => e.Historial)
                .Include(e => e.HistorialAsignaciones)
                    .ThenInclude(h => h.UsuarioAnterior)
                .Include(e => e.HistorialAsignaciones)
                    .ThenInclude(h => h.UsuarioNuevo)
                .FirstOrDefaultAsync(e => e.Id == id);

            // Licencias individuales asignadas a este equipo
            var licenciasIndividuales = await _context.Licencias
                .Include(l => l.TipoSoftware)
                .Where(l => l.EquipoId == id)
                .ToListAsync();

            ViewBag.LicenciasIndividuales = licenciasIndividuales;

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
        public async Task<IActionResult> Create([Bind("Nombre,EtiquetaInterna,UsuarioId,Usuario2Id,UbicacionId,Marca,Modelo,NumeroSerie,MacWifi,Procesador,Ram,Disco,BackupAzure,ProveedorId,FechaCompra,Observaciones")] Equipo equipo)
        {
            ModelState.Remove("Usuario");
            ModelState.Remove("Usuario2");
            ModelState.Remove("Ubicacion");
            ModelState.Remove("Proveedor");
            ModelState.Remove("EquipoLicencias");
            ModelState.Remove("Historial");
            ModelState.Remove("HistorialAsignaciones");
            if (equipo.ProveedorId == 0) equipo.ProveedorId = null;
            if (equipo.UsuarioId == 0) equipo.UsuarioId = null;
            if (equipo.Usuario2Id == 0) equipo.Usuario2Id = null;

            if (ModelState.IsValid)
            {
                equipo.FechaCreacion = DateTime.Now;
                equipo.FechaModificacion = DateTime.Now;
                _context.Add(equipo);
                await _context.SaveChangesAsync();
                TempData["Exito"] = $"Equipo \"{equipo.Nombre}\" creado correctamente.";
                return RedirectToAction(nameof(Index));
            }

            CargarDropdowns(equipo.UsuarioId, equipo.Usuario2Id, equipo.UbicacionId, equipo.ProveedorId);
            return View(equipo);
        }

        // GET: Equipos/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var equipo = await _context.Equipos.FindAsync(id);
            if (equipo == null) return NotFound();

            CargarDropdowns(equipo.UsuarioId, equipo.Usuario2Id, equipo.UbicacionId, equipo.ProveedorId);
            return View(equipo);
        }

        // POST: Equipos/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Nombre,EtiquetaInterna,UsuarioId,Usuario2Id,UbicacionId,Marca,Modelo,NumeroSerie,MacWifi,Procesador,Ram,Disco,BackupAzure,ProveedorId,FechaCompra,Observaciones,FechaCreacion")] Equipo equipo)
        {
            if (id != equipo.Id) return NotFound();

            ModelState.Remove("Usuario");
            ModelState.Remove("Usuario2");
            ModelState.Remove("Ubicacion");
            ModelState.Remove("Proveedor");
            ModelState.Remove("EquipoLicencias");
            ModelState.Remove("Historial");
            ModelState.Remove("HistorialAsignaciones");
            if (equipo.ProveedorId == 0) equipo.ProveedorId = null;
            if (equipo.UsuarioId == 0) equipo.UsuarioId = null;
            if (equipo.Usuario2Id == 0) equipo.Usuario2Id = null;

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

            CargarDropdowns(equipo.UsuarioId, equipo.Usuario2Id, equipo.UbicacionId, equipo.ProveedorId);
            return View(equipo);
        }

        // GET: Equipos/Reasignar/5
        public async Task<IActionResult> Reasignar(int? id)
        {
            if (id == null) return NotFound();

            var equipo = await _context.Equipos
                .Include(e => e.Usuario)
                .Include(e => e.Usuario2)
                .FirstOrDefaultAsync(e => e.Id == id);

            if (equipo == null) return NotFound();

            var usuarios = await _context.Usuarios
                .Where(u => u.Estado == EstadoUsuario.Activo)
                .OrderBy(u => u.NombreCompleto)
                .ToListAsync();

            ViewBag.Usuarios = new SelectList(usuarios, "Id", "NombreCompleto");
            ViewBag.Usuarios2 = new SelectList(usuarios, "Id", "NombreCompleto");
            return View(equipo);
        }

        // POST: Equipos/Reasignar/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Reasignar(int id, int? nuevoUsuarioId, int? nuevoUsuario2Id, string? comentario)
        {
            var equipo = await _context.Equipos.FindAsync(id);
            if (equipo == null) return NotFound();

            _context.HistorialAsignaciones.Add(new HistorialAsignacion
            {
                EquipoId = id,
                UsuarioAnteriorId = equipo.UsuarioId,
                UsuarioNuevoId = nuevoUsuarioId == 0 ? null : nuevoUsuarioId,
                Fecha = DateTime.Now,
                Comentario = comentario?.Trim()
            });

            equipo.UsuarioId = nuevoUsuarioId == 0 ? null : nuevoUsuarioId;
            equipo.Usuario2Id = nuevoUsuario2Id == 0 ? null : nuevoUsuario2Id;
            equipo.FechaModificacion = DateTime.Now;

            await _context.SaveChangesAsync();
            TempData["Exito"] = $"Equipo \"{equipo.Nombre}\" reasignado correctamente.";
            return RedirectToAction(nameof(Details), new { id });
        }

        // GET: Equipos/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var equipo = await _context.Equipos
                .Include(e => e.Usuario)
                .Include(e => e.Usuario2)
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

        // POST: Equipos/AgregarHistorial
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AgregarHistorial(int equipoId, DateTime fecha, string descripcion)
        {
            if (!string.IsNullOrWhiteSpace(descripcion))
            {
                _context.HistorialEquipo.Add(new HistorialEquipo
                {
                    EquipoId = equipoId,
                    Fecha = fecha,
                    Descripcion = descripcion.Trim()
                });
                await _context.SaveChangesAsync();
                TempData["Exito"] = "Entrada agregada al historial.";
            }
            return RedirectToAction(nameof(Details), new { id = equipoId });
        }

        // POST: Equipos/EliminarHistorial
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EliminarHistorial(int historialId, int equipoId)
        {
            var entrada = await _context.HistorialEquipo.FindAsync(historialId);
            if (entrada != null)
            {
                _context.HistorialEquipo.Remove(entrada);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Details), new { id = equipoId });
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

        private bool EquipoExists(int id) =>
            _context.Equipos.Any(e => e.Id == id);

        private void CargarDropdowns(int? usuarioId = null, int? usuario2Id = null, int? ubicacionId = null, int? proveedorId = null)
        {
            var usuarios = _context.Usuarios
                .Where(u => u.Estado == EstadoUsuario.Activo)
                .OrderBy(u => u.NombreCompleto)
                .ToList();

            ViewBag.Usuarios = new SelectList(usuarios, "Id", "NombreCompleto", usuarioId);
            ViewBag.Usuarios2 = new SelectList(usuarios, "Id", "NombreCompleto", usuario2Id);

            ViewBag.Ubicaciones = new SelectList(
                _context.Ubicaciones
                    .Where(u => u.EmpresaId == EmpresaActualId && u.Activo)
                    .OrderBy(u => u.Nombre),
                "Id", "Nombre", ubicacionId);

            ViewBag.Proveedores = new SelectList(
                _context.Proveedores.Where(p => p.Activo).OrderBy(p => p.Nombre),
                "Id", "Nombre", proveedorId);
        }
    }
}
