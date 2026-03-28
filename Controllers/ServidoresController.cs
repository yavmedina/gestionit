using BWTSistemaGestion.Data;
using BWTSistemaGestion.Models.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace BWTSistemaGestion.Controllers
{
    public class ServidoresController : BaseController
    {
        public ServidoresController(ApplicationDbContext context) : base(context)
        {
        }

        // GET: Servidores
        public async Task<IActionResult> Index()
        {
            var servidores = await _context.Servidores
                .Where(s => s.EmpresaId == EmpresaActualId)
                .Include(s => s.Ubicacion)
                .Include(s => s.Empresa)
                .OrderBy(s => s.Ubicacion.Nombre)
                .ThenBy(s => s.Nombre)
                .ToListAsync();

            return View(servidores);
        }

        // GET: Servidores/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var servidor = await _context.Servidores
                .Include(s => s.Ubicacion)
                .Include(s => s.Empresa)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (servidor == null) return NotFound();

            return View(servidor);
        }

        // GET: Servidores/Create
        public IActionResult Create()
        {
            CargarDropdowns();
            return View();
        }

        // POST: Servidores/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Nombre,Ip,Funcion,UbicacionId,EmpresaId,SistemaOperativo,Procesador,Ram,Disco,Observaciones")] Servidor servidor)
        {
            ModelState.Remove("Ubicacion");
            ModelState.Remove("Empresa");

            if (ModelState.IsValid)
            {
                servidor.FechaCreacion = DateTime.Now;
                servidor.FechaModificacion = DateTime.Now;
                _context.Add(servidor);
                await _context.SaveChangesAsync();
                TempData["Exito"] = $"Servidor \"{servidor.Nombre}\" creado correctamente.";
                return RedirectToAction(nameof(Index));
            }

            CargarDropdowns(servidor.EmpresaId, servidor.UbicacionId);
            return View(servidor);
        }

        // GET: Servidores/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var servidor = await _context.Servidores.FindAsync(id);
            if (servidor == null) return NotFound();

            CargarDropdowns(servidor.EmpresaId, servidor.UbicacionId);
            return View(servidor);
        }

        // POST: Servidores/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Nombre,Ip,Funcion,UbicacionId,EmpresaId,SistemaOperativo,Procesador,Ram,Disco,Observaciones,FechaCreacion")] Servidor servidor)
        {
            if (id != servidor.Id) return NotFound();

            ModelState.Remove("Ubicacion");
            ModelState.Remove("Empresa");

            if (ModelState.IsValid)
            {
                try
                {
                    servidor.FechaModificacion = DateTime.Now;
                    _context.Update(servidor);
                    await _context.SaveChangesAsync();
                    TempData["Exito"] = $"Servidor \"{servidor.Nombre}\" actualizado correctamente.";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Servidores.Any(s => s.Id == servidor.Id)) return NotFound();
                    throw;
                }
                return RedirectToAction(nameof(Index));
            }

            CargarDropdowns(servidor.EmpresaId, servidor.UbicacionId);
            return View(servidor);
        }

        // GET: Servidores/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var servidor = await _context.Servidores
                .Include(s => s.Ubicacion)
                .Include(s => s.Empresa)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (servidor == null) return NotFound();

            return View(servidor);
        }

        // POST: Servidores/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var servidor = await _context.Servidores.FindAsync(id);
            if (servidor != null)
            {
                _context.Servidores.Remove(servidor);
                await _context.SaveChangesAsync();
                TempData["Exito"] = $"Servidor \"{servidor.Nombre}\" eliminado correctamente.";
            }
            return RedirectToAction(nameof(Index));
        }

        private void CargarDropdowns(int? empresaId = null, int? ubicacionId = null)
        {
            var empId = empresaId ?? EmpresaActualId;

            ViewBag.Empresas = new SelectList(
                _context.Empresas.Where(e => e.Activo).OrderBy(e => e.Nombre),
                "Id", "Nombre", empId);

            ViewBag.Ubicaciones = new SelectList(
                _context.Ubicaciones.Where(u => u.EmpresaId == empId && u.Activo).OrderBy(u => u.Nombre),
                "Id", "Nombre", ubicacionId);
        }
    }
}
