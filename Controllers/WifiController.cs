using GestionIT.Data;
using GestionIT.Models.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GestionIT.Controllers
{
    public class WifiController : BaseController
    {
        public WifiController(ApplicationDbContext context) : base(context)
        {
        }

        // GET: Wifi (página principal con ambas secciones)
        public async Task<IActionResult> Index()
        {
            var redes = await _context.RedesWifi.OrderBy(r => r.SSID).ToListAsync();
            var aps = await _context.AccesPoints.OrderBy(a => a.Nombre).ToListAsync();
            ViewBag.AccesPoints = aps;
            return View(redes);
        }

        // ── Redes Wifi ────────────────────────────────────────────────

        // GET: Wifi/CrearRed
        public IActionResult CrearRed() => View();

        // POST: Wifi/CrearRed
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CrearRed([Bind("SSID,Clave")] RedWifi red)
        {
            if (ModelState.IsValid)
            {
                _context.Add(red);
                await _context.SaveChangesAsync();
                TempData["Exito"] = $"Red \"{red.SSID}\" agregada.";
                return RedirectToAction(nameof(Index));
            }
            return View(red);
        }

        // GET: Wifi/EditarRed/5
        public async Task<IActionResult> EditarRed(int? id)
        {
            if (id == null) return NotFound();
            var red = await _context.RedesWifi.FindAsync(id);
            if (red == null) return NotFound();
            return View(red);
        }

        // POST: Wifi/EditarRed/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditarRed(int id, [Bind("Id,SSID,Clave")] RedWifi red)
        {
            if (id != red.Id) return NotFound();
            if (ModelState.IsValid)
            {
                _context.Update(red);
                await _context.SaveChangesAsync();
                TempData["Exito"] = $"Red \"{red.SSID}\" actualizada.";
                return RedirectToAction(nameof(Index));
            }
            return View(red);
        }

        // POST: Wifi/EliminarRed/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EliminarRed(int id)
        {
            var red = await _context.RedesWifi.FindAsync(id);
            if (red != null)
            {
                _context.RedesWifi.Remove(red);
                await _context.SaveChangesAsync();
                TempData["Exito"] = $"Red \"{red.SSID}\" eliminada.";
            }
            return RedirectToAction(nameof(Index));
        }

        // ── Access Points ─────────────────────────────────────────────

        // GET: Wifi/CrearAP
        public IActionResult CrearAP() => View();

        // POST: Wifi/CrearAP
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CrearAP([Bind("Nombre,Modelo,MacAddress,IP")] AccesPoint ap)
        {
            if (ModelState.IsValid)
            {
                _context.Add(ap);
                await _context.SaveChangesAsync();
                TempData["Exito"] = $"Access Point \"{ap.Nombre}\" agregado.";
                return RedirectToAction(nameof(Index));
            }
            return View(ap);
        }

        // GET: Wifi/EditarAP/5
        public async Task<IActionResult> EditarAP(int? id)
        {
            if (id == null) return NotFound();
            var ap = await _context.AccesPoints.FindAsync(id);
            if (ap == null) return NotFound();
            return View(ap);
        }

        // POST: Wifi/EditarAP/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditarAP(int id, [Bind("Id,Nombre,Modelo,MacAddress,IP")] AccesPoint ap)
        {
            if (id != ap.Id) return NotFound();
            if (ModelState.IsValid)
            {
                _context.Update(ap);
                await _context.SaveChangesAsync();
                TempData["Exito"] = $"Access Point \"{ap.Nombre}\" actualizado.";
                return RedirectToAction(nameof(Index));
            }
            return View(ap);
        }

        // POST: Wifi/EliminarAP/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EliminarAP(int id)
        {
            var ap = await _context.AccesPoints.FindAsync(id);
            if (ap != null)
            {
                _context.AccesPoints.Remove(ap);
                await _context.SaveChangesAsync();
                TempData["Exito"] = $"Access Point \"{ap.Nombre}\" eliminado.";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
