using GestionIT.Data;
using GestionIT.Models.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GestionIT.Controllers
{
    public class UsuariosVPNController : BaseController
    {
        public UsuariosVPNController(ApplicationDbContext context) : base(context)
        {
        }

        // GET: UsuariosVPN
        public async Task<IActionResult> Index()
        {
            var usuarios = await _context.UsuariosVPN
                .OrderBy(u => u.FechaBaja != null ? 1 : 0)
                .ThenBy(u => u.NombreCompleto)
                .ToListAsync();
            return View(usuarios);
        }

        // GET: UsuariosVPN/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();
            var usuario = await _context.UsuariosVPN.FindAsync(id);
            if (usuario == null) return NotFound();
            return View(usuario);
        }

        // GET: UsuariosVPN/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: UsuariosVPN/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("NombreCompleto,UsuarioAD,Recurso1,Recurso2,Recurso3,FechaAlta")] UsuarioVPN usuario)
        {
            if (ModelState.IsValid)
            {
                _context.Add(usuario);
                await _context.SaveChangesAsync();
                TempData["Exito"] = $"Usuario VPN \"{usuario.NombreCompleto}\" creado correctamente.";
                return RedirectToAction(nameof(Index));
            }
            return View(usuario);
        }

        // GET: UsuariosVPN/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var usuario = await _context.UsuariosVPN.FindAsync(id);
            if (usuario == null) return NotFound();
            return View(usuario);
        }

        // POST: UsuariosVPN/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,NombreCompleto,UsuarioAD,Recurso1,Recurso2,Recurso3,FechaAlta,FechaBaja")] UsuarioVPN usuario)
        {
            if (id != usuario.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(usuario);
                    await _context.SaveChangesAsync();
                    TempData["Exito"] = $"Usuario VPN \"{usuario.NombreCompleto}\" actualizado correctamente.";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.UsuariosVPN.Any(u => u.Id == usuario.Id)) return NotFound();
                    throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(usuario);
        }

        // GET: UsuariosVPN/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var usuario = await _context.UsuariosVPN.FindAsync(id);
            if (usuario == null) return NotFound();
            return View(usuario);
        }

        // POST: UsuariosVPN/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var usuario = await _context.UsuariosVPN.FindAsync(id);
            if (usuario != null)
            {
                _context.UsuariosVPN.Remove(usuario);
                await _context.SaveChangesAsync();
                TempData["Exito"] = $"Usuario VPN \"{usuario.NombreCompleto}\" eliminado.";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
