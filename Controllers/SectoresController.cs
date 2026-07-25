using GestionIT.Data;
using GestionIT.Models.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GestionIT.Controllers
{
    public class SectoresController : BaseController
    {
        public SectoresController(ApplicationDbContext context) : base(context)
        {
        }

        // GET: Sectores
        public async Task<IActionResult> Index()
        {
            var sectores = await _context.Sectores
                .OrderBy(s => s.Nombre)
                .ToListAsync();
            return View(sectores);
        }

        // GET: Sectores/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Sectores/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Nombre,Activo")] Sector sector)
        {
            ModelState.Remove("Usuarios");
            if (ModelState.IsValid)
            {
                _context.Add(sector);
                await _context.SaveChangesAsync();
                TempData["Exito"] = $"Sector \"{sector.Nombre}\" creado correctamente.";
                return RedirectToAction(nameof(Index));
            }
            return View(sector);
        }

        // GET: Sectores/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var sector = await _context.Sectores.FindAsync(id);
            if (sector == null) return NotFound();
            return View(sector);
        }

        // POST: Sectores/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Nombre,Activo")] Sector sector)
        {
            if (id != sector.Id) return NotFound();
            ModelState.Remove("Usuarios");
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(sector);
                    await _context.SaveChangesAsync();
                    TempData["Exito"] = $"Sector \"{sector.Nombre}\" actualizado.";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Sectores.Any(s => s.Id == sector.Id)) return NotFound();
                    throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(sector);
        }

        // POST: Sectores/ToggleActivo/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleActivo(int id)
        {
            var sector = await _context.Sectores.FindAsync(id);
            if (sector == null) return NotFound();
            sector.Activo = !sector.Activo;
            await _context.SaveChangesAsync();
            var estado = sector.Activo ? "activado" : "desactivado";
            TempData["Exito"] = $"Sector \"{sector.Nombre}\" {estado}.";
            return RedirectToAction(nameof(Index));
        }
    }
}
