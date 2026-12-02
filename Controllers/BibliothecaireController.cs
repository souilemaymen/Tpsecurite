using tpsecurite.Data;
using tpsecurite.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace tpsecurite.Controllers;

[Authorize(Roles = "Bibliothecaire")]
public class BibliothecaireController : Controller
{
    private const string Champs =
        "Titre,Auteur,AnneePublication,Disponible,Isbn,NombreExemplaires,NombreDisponibles";

    private readonly ApplicationDbContext _context;

    public BibliothecaireController(ApplicationDbContext context) => _context = context;

    public async Task<IActionResult> Index(string? q)
    {
        var query = _context.Livres.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(q))
        {
            q = q.Trim();
            query = query.Where(l => l.Titre.Contains(q)
                                  || l.Auteur.Contains(q)
                                  || (l.Isbn != null && l.Isbn.Contains(q)));
        }

        ViewData["Recherche"] = q;
        return View(await query.OrderBy(l => l.Titre).ToListAsync());
    }

    public IActionResult Create() => View(new Livre());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind(Champs)] Livre livre)
    {
        ModelState.ValiderExemplaires(livre);
        if (!ModelState.IsValid) return View(livre);

        _context.Add(livre);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id is null) return NotFound();
        var livre = await _context.Livres.FindAsync(id);
        return livre is null ? NotFound() : View(livre);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id," + Champs)] Livre livre)
    {
        if (id != livre.Id) return NotFound();

        ModelState.ValiderExemplaires(livre);
        if (!ModelState.IsValid) return View(livre);

        try
        {
            _context.Update(livre);
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!await _context.Livres.AnyAsync(l => l.Id == id)) return NotFound();
            throw;
        }
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id is null) return NotFound();
        var livre = await _context.Livres.AsNoTracking().FirstOrDefaultAsync(l => l.Id == id);
        return livre is null ? NotFound() : View(livre);
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var livre = await _context.Livres.FindAsync(id);
        if (livre is not null)
        {
            _context.Livres.Remove(livre);
            await _context.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Emprunts()
    {
        var enCirculation = await _context.Livres.AsNoTracking()
            .Where(l => l.NombreDisponibles < l.NombreExemplaires)
            .OrderBy(l => l.Titre)
            .ToListAsync();
        return View(enCirculation);
    }
}