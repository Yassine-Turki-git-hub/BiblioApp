using BiblioApp.Data;
using BiblioApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

public class AuteurController : Controller
{
    private readonly BiblioContext _context;
    public AuteurController(BiblioContext context)
    {
        _context = context;
    }

    //list all Auteurs
    public async Task<IActionResult> Index(string search)
    {
        var query = _context.Auteurs
            .Include(a => a.Livres)
            .AsQueryable();

        if (!string.IsNullOrEmpty(search))
        {
            query = query.Where(a =>
                a.Nom.Contains(search) ||
                a.Prenom.Contains(search));
        }

        var auteurs = await query.ToListAsync();

        return View(auteurs);
    }

    //see details
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }
        var auteur = await _context.Auteurs
            .Include(a => a.Livres)
            .FirstOrDefaultAsync(a => a.Id == id);
        if (auteur == null)
            return NotFound();
        return View(auteur);
    }

    //show create form
    public IActionResult Create()
    {
        return View();
    }

    //create Auteur
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Auteur auteur)
    {
        if (ModelState.IsValid)
        {
            _context.Add(auteur);

            await _context.SaveChangesAsync();

            TempData["Success"] =
                "Auteur ajouté avec succès";

            return RedirectToAction(nameof(Index));
        }

        return View(auteur);
    }

    //show edit form
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
            return NotFound();
        var auteur = await _context.Auteurs.FindAsync(id);
        if (auteur == null)
            return NotFound();
        return View(auteur);
    }

    //update auteur
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Auteur auteur)
    {
        if (id != auteur.Id)
            return NotFound();

        if (ModelState.IsValid)
        {
            _context.Update(auteur);

            await _context.SaveChangesAsync();

            TempData["Success"] =
                "Auteur modifié avec succès";

            return RedirectToAction(nameof(Index));
        }

        return View(auteur);
    }

    //show delete confirmation
    public async Task<IActionResult> Delete(int? id)
    {
        if(id == null)
            return NotFound();
        var auteur = await _context.Auteurs.FirstOrDefaultAsync(a => a.Id == id);
        if (auteur == null)
        {
            return NotFound();
        }
        return View(auteur);
    }

    //delete auteur
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var auteur =
            await _context.Auteurs.FindAsync(id);

        if (auteur != null)
        {
            _context.Auteurs.Remove(auteur);

            await _context.SaveChangesAsync();

            TempData["Success"] =
                "Auteur supprimé avec succès";
        }

        return RedirectToAction(nameof(Index));
    }
}