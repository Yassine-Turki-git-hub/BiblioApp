using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using BiblioApp.Data;
using BiblioApp.Models;

namespace BiblioApp.Controllers;

public class LivreController : Controller
{
    private readonly BiblioContext _context;

    public LivreController(BiblioContext context)
    {
        _context = context;
    }

    // LIST + SEARCH
    public async Task<IActionResult> Index(string search)
    {
        var query = _context.Livres
            .Include(l => l.Auteur)
            .Include(l => l.Emprunts)
            .AsQueryable();

        if (!string.IsNullOrEmpty(search))
        {
            query = query.Where(l =>
                l.Titre.Contains(search) ||
                l.ISBN.Contains(search) ||
                l.Auteur.Nom.Contains(search) ||
                l.Auteur.Prenom.Contains(search));
        }

        var livres = await query.ToListAsync();

        return View(livres);
    }

    // DETAILS
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
            return NotFound();

        var livre = await _context.Livres
            .Include(l => l.Auteur)
            .Include(l => l.Emprunts)
            .FirstOrDefaultAsync(l => l.Id == id);

        if (livre == null)
            return NotFound();

        return View(livre);
    }

    // CREATE GET
    public IActionResult Create()
    {
        ViewData["AuteurId"] = new SelectList(
            _context.Auteurs,
            "Id",
            "NomComplet"
        );

        return View();
    }

    // CREATE POST
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Livre livre)
    {
        if (ModelState.IsValid)
        {
            _context.Add(livre);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Livre ajouté avec succès.";

            return RedirectToAction(nameof(Index));
        }

        ViewData["AuteurId"] = new SelectList(
            _context.Auteurs,
            "Id",
            "NomComplet",
            livre.AuteurId
        );

        return View(livre);
    }

    // EDIT GET
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
            return NotFound();

        var livre = await _context.Livres.FindAsync(id);

        if (livre == null)
            return NotFound();

        ViewData["AuteurId"] = new SelectList(
            _context.Auteurs,
            "Id",
            "NomComplet",
            livre.AuteurId
        );

        return View(livre);
    }

    // EDIT POST
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Livre livre)
    {
        if (id != livre.Id)
            return NotFound();

        if (ModelState.IsValid)
        {
            _context.Update(livre);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Livre modifié avec succès.";

            return RedirectToAction(nameof(Index));
        }

        ViewData["AuteurId"] = new SelectList(
            _context.Auteurs,
            "Id",
            "NomComplet",
            livre.AuteurId
        );

        return View(livre);
    }

    // DELETE GET
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
            return NotFound();

        var livre = await _context.Livres
            .Include(l => l.Auteur)
            .FirstOrDefaultAsync(l => l.Id == id);

        if (livre == null)
            return NotFound();

        return View(livre);
    }

    // DELETE POST
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var livre = await _context.Livres.FindAsync(id);

        if (livre != null)
        {
            _context.Livres.Remove(livre);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Livre supprimé avec succès.";
        }

        return RedirectToAction(nameof(Index));
    }
}