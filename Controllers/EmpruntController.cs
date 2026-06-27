using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using BiblioApp.Data;
using BiblioApp.Models;
using BiblioApp.Services;

namespace BiblioApp.Controllers;

public class EmpruntController : Controller
{
    private readonly BiblioContext _context;
    private readonly IEmailService _emailService;

    public EmpruntController(BiblioContext context, IEmailService emailService)
    {
        _context = context;
        _emailService = emailService;
    }

    // ── INDEX (active borrowings + search) ────────────────────────
    public async Task<IActionResult> Index(string search)
    {
        var query = _context.Emprunts
            .Include(e => e.Livre)
            .ThenInclude(l => l.Auteur)
            .Where(e => e.DateRetour == null)
            .AsQueryable();

        if (!string.IsNullOrEmpty(search))
        {
            query = query.Where(e =>
                e.NomEmprunteur.Contains(search) ||
                e.Livre.Titre.Contains(search));
        }

        var emprunts = await query
            .OrderBy(e => e.DateLimite)   // soonest deadline first
            .ToListAsync();

        return View(emprunts);
    }

    // ── DETAILS ───────────────────────────────────────────────────
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();

        var emprunt = await _context.Emprunts
            .Include(e => e.Livre)
            .ThenInclude(l => l.Auteur)
            .FirstOrDefaultAsync(e => e.Id == id);

        if (emprunt == null) return NotFound();

        return View(emprunt);
    }

    // ── CREATE GET ────────────────────────────────────────────────
    public IActionResult Create()
    {
        LoadAvailableBooks();
        return View();
    }

    // ── CREATE POST ───────────────────────────────────────────────
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Emprunt emprunt)
    {
        if (ModelState.IsValid)
        {
            emprunt.DateEmprunt = DateTime.Now;

            _context.Add(emprunt);
            await _context.SaveChangesAsync();

            var empruntAvecLivre = await _context.Emprunts
                .Include(e => e.Livre)
                .FirstOrDefaultAsync(e => e.Id == emprunt.Id);

            // Send confirmation email (failure must not block the save)
            try
            {
                await _emailService.SendEmailAsync(
                    emprunt.EmailEmprunteur,
                    emprunt.NomEmprunteur,
                    "✅ Confirmation d'emprunt — BiblioApp",
                    BuildConfirmationEmail(empruntAvecLivre!));
            }
            catch { /* log in production */ }

            TempData["Success"] = "Emprunt enregistré avec succès.";
            return RedirectToAction(nameof(Index));
        }

        LoadAvailableBooks(emprunt.LivreId);
        return View(emprunt);
    }

    // ── RETURN BOOK ───────────────────────────────────────────────
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Retourner(int id)
    {
        var emprunt = await _context.Emprunts
            .Include(e => e.Livre)
            .FirstOrDefaultAsync(e => e.Id == id);

        if (emprunt == null) return NotFound();

        emprunt.DateRetour = DateTime.Now;
        await _context.SaveChangesAsync();

        TempData["Success"] = "Livre retourné avec succès.";
        return RedirectToAction(nameof(Index));
    }

    // ── DELETE GET ────────────────────────────────────────────────
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();

        var emprunt = await _context.Emprunts
            .Include(e => e.Livre)
            .ThenInclude(l => l.Auteur)
            .FirstOrDefaultAsync(e => e.Id == id);

        if (emprunt == null) return NotFound();

        return View(emprunt);
    }

    // ── DELETE POST ───────────────────────────────────────────────
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var emprunt = await _context.Emprunts.FindAsync(id);

        if (emprunt != null)
        {
            _context.Emprunts.Remove(emprunt);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Emprunt supprimé avec succès.";
        }

        return RedirectToAction(nameof(Index));
    }

    // ── PRIVATE HELPERS ───────────────────────────────────────────

    private void LoadAvailableBooks(int? selectedId = null)
    {
        var livresDisponibles = _context.Livres
            .Include(l => l.Emprunts)
            .Where(l => !l.Emprunts.Any(e => e.DateRetour == null))
            .ToList();

        ViewData["LivreId"] = new SelectList(
            livresDisponibles, "Id", "Titre", selectedId);
    }

    private static string BuildConfirmationEmail(Emprunt e)
    {
        return $"""
        <div style="font-family:Arial,sans-serif;max-width:600px;margin:auto;border:1px solid #ddd;border-radius:8px;overflow:hidden;">
          <div style="background:#388E3C;padding:24px;color:#fff;">
            <h2 style="margin:0;">✅ Confirmation d'emprunt</h2>
          </div>
          <div style="padding:24px;">
            <p>Bonjour <strong>{e.NomEmprunteur}</strong>,</p>
            <p>Votre emprunt du livre <strong>« {e.Livre?.Titre ?? "N/A"} »</strong> a bien été enregistré.</p>
            <p>Date limite de retour : <strong>{e.DateLimite:dd/MM/yyyy}</strong></p>
            <p>Merci et bonne lecture !</p>
            <hr style="border:none;border-top:1px solid #eee;margin:24px 0;"/>
            <p style="font-size:12px;color:#888;">BiblioApp — Gestion de bibliothèque</p>
          </div>
        </div>
        """;
    }
}