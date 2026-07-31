using GestionIT.Data;
using GestionIT.Models.Entities;
using GestionIT.Models.Enums;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace GestionIT.Controllers
{
    public class UsuariosController : BaseController
    {
        public UsuariosController(ApplicationDbContext context) : base(context)
        {
        }

        // GET: Usuarios
        public async Task<IActionResult> Index()
        {
            var usuarios = await _context.Usuarios
                .Include(u => u.Sector)
                .Include(u => u.Equipos)
                .OrderBy(u => u.Sector.Nombre)
                .ThenBy(u => u.NombreCompleto)
                .ToListAsync();

            var celulares = await _context.Celulares
                .Where(c => c.Activo && c.UsuarioId != null)
                .ToListAsync();

            ViewBag.Celulares = celulares;
            return View(usuarios);
        }

        // GET: Usuarios/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var usuario = await _context.Usuarios
                .Include(u => u.Sector)
                .Include(u => u.Equipos)
                    .ThenInclude(e => e.Ubicacion)
                .Include(u => u.Historial)
                .FirstOrDefaultAsync(u => u.Id == id);

            if (usuario == null) return NotFound();

            var celular = await _context.Celulares
                .FirstOrDefaultAsync(c => c.UsuarioId == id && c.Activo);

            ViewBag.Celular = celular;
            return View(usuario);
        }

        // GET: Usuarios/Create
        public IActionResult Create()
        {
            CargarDropdowns();
            return View();
        }

        // POST: Usuarios/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("NombreCompleto,SectorId,FechaAlta")] Usuario usuario)
        {
            ModelState.Remove("Sector");
            ModelState.Remove("Equipos");
            ModelState.Remove("Historial");

            if (ModelState.IsValid)
            {
                usuario.Estado = EstadoUsuario.Activo;
                _context.Add(usuario);
                await _context.SaveChangesAsync();
                TempData["Exito"] = $"Usuario \"{usuario.NombreCompleto}\" creado correctamente.";
                return RedirectToAction(nameof(Index));
            }

            CargarDropdowns(usuario.SectorId);
            return View(usuario);
        }

        // GET: Usuarios/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var usuario = await _context.Usuarios.FindAsync(id);
            if (usuario == null) return NotFound();
            CargarDropdowns(usuario.SectorId);
            ViewBag.Estados = new SelectList(
                new[] {
                    new { Value = "Activo", Text = "Activo" },
                    new { Value = "Transicion", Text = "En Transición" },
                    new { Value = "Baja", Text = "Baja" }
                }, "Value", "Text", usuario.Estado.ToString());
            return View(usuario);
        }

        // POST: Usuarios/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,NombreCompleto,SectorId,Estado,FechaAlta,FechaBaja")] Usuario usuario,
            string? estadoAnterior, string? comentarioEstado, string? fechaCambioEstado)
        {
            if (id != usuario.Id) return NotFound();

            ModelState.Remove("Sector");
            ModelState.Remove("Equipos");
            ModelState.Remove("Historial");
            ModelState.Remove("FechaBaja");

            if (ModelState.IsValid)
            {
                if (usuario.Estado == EstadoUsuario.Baja && !usuario.FechaBaja.HasValue)
                    usuario.FechaBaja = DateTime.Now;

                if (usuario.Estado != EstadoUsuario.Baja)
                    usuario.FechaBaja = null;

                bool estadoCambio = !string.Equals(estadoAnterior, usuario.Estado.ToString(), StringComparison.OrdinalIgnoreCase);
                if (estadoCambio)
                {
                    var textoEstado = usuario.Estado switch
                    {
                        EstadoUsuario.Transicion => "En Transición",
                        EstadoUsuario.Baja => "Baja",
                        _ => "Activo"
                    };

                    var descripcion = string.IsNullOrWhiteSpace(comentarioEstado)
                        ? $"Estado cambiado a {textoEstado}"
                        : comentarioEstado.Trim();


                    DateTime fechaHistorial = DateTime.TryParse(fechaCambioEstado, out var fechaParsed)
                        ? fechaParsed
                        : DateTime.Now;

                    _context.HistorialUsuario.Add(new HistorialUsuario
                    {
                        UsuarioId = usuario.Id,
                        Fecha = fechaHistorial,
                        Descripcion = descripcion
                    });
                }

                try
                {
                    _context.Update(usuario);
                    await _context.SaveChangesAsync();
                    TempData["Exito"] = $"Usuario \"{usuario.NombreCompleto}\" actualizado correctamente.";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Usuarios.Any(u => u.Id == usuario.Id)) return NotFound();
                    throw;
                }
                return RedirectToAction(nameof(Index));
            }

            CargarDropdowns(usuario.SectorId);
            ViewBag.Estados = new SelectList(
                new[] {
                    new { Value = "Activo", Text = "Activo" },
                    new { Value = "Transicion", Text = "En Transición" },
                    new { Value = "Baja", Text = "Baja" }
                }, "Value", "Text", usuario.Estado.ToString());
            return View(usuario);
        }

        // POST: Usuarios/AgregarHistorial
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AgregarHistorial(int usuarioId, DateTime fecha, string descripcion)
        {
            if (!string.IsNullOrWhiteSpace(descripcion))
            {
                _context.HistorialUsuario.Add(new HistorialUsuario
                {
                    UsuarioId = usuarioId,
                    Fecha = fecha,
                    Descripcion = descripcion.Trim()
                });
                await _context.SaveChangesAsync();
                TempData["Exito"] = "Entrada agregada al historial.";
            }
            return RedirectToAction(nameof(Details), new { id = usuarioId });
        }

        // POST: Usuarios/EliminarHistorial
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EliminarHistorial(int historialId, int usuarioId)
        {
            var entrada = await _context.HistorialUsuario.FindAsync(historialId);
            if (entrada != null)
            {
                _context.HistorialUsuario.Remove(entrada);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Details), new { id = usuarioId });
        }

        // GET: Usuarios/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var usuario = await _context.Usuarios
                .Include(u => u.Sector)
                .Include(u => u.Equipos)
                .FirstOrDefaultAsync(u => u.Id == id);

            if (usuario == null) return NotFound();
            return View(usuario);
        }

        // POST: Usuarios/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var usuario = await _context.Usuarios
                .Include(u => u.Equipos)
                .FirstOrDefaultAsync(u => u.Id == id);

            if (usuario != null)
            {
                if (usuario.Equipos.Any())
                {
                    TempData["Error"] = $"No se puede eliminar \"{usuario.NombreCompleto}\" porque tiene equipos asignados.";
                    return RedirectToAction(nameof(Index));
                }
                _context.Usuarios.Remove(usuario);
                await _context.SaveChangesAsync();
                TempData["Exito"] = $"Usuario \"{usuario.NombreCompleto}\" eliminado.";
            }
            return RedirectToAction(nameof(Index));
        }


        // GET: Usuarios/Transicion
        public async Task<IActionResult> Transicion()
        {
            var usuarios = await _context.Usuarios
                .Include(u => u.Sector)
                .Include(u => u.Historial)
                .Where(u => u.Estado == EstadoUsuario.Transicion)
                .OrderBy(u => u.NombreCompleto)
                .ToListAsync();

            return View(usuarios);
        }

        private void CargarDropdowns(int? sectorId = null)
        {
            ViewBag.Sectores = new SelectList(
                _context.Sectores.Where(s => s.Activo).OrderBy(s => s.Nombre),
                "Id", "Nombre", sectorId);
        }
    }
}
