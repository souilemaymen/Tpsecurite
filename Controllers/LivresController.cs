using tpsecurite.Data;
using tpsecurite.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace tpsecurite.Controllers;

[Authorize]
public class LivresController : Controller
{
    private readonly ApplicationDbContext _context;

    public LivresController(ApplicationDbContext context) => _context = context;

    [AllowAnonymous]
    public async Task<IActionResult> Index()
    {
        var livres = await _context.Livres.AsNoTracking().OrderBy(l => l.Titre).ToListAsync();
        return View(livres);
    }

    [AllowAnonymous]
    public async Task<IActionResult> Details(int? id)
    {
        if (id is null) return NotFound();

        var livre = await _context.Livres.AsNoTracking().FirstOrDefaultAsync(l => l.Id == id);
        if (livre is null) return NotFound();

        return View(livre);
    }

    [Authorize(Roles = "Admin")]
    public IActionResult Create() => View(new Livre());

    [HttpPost, ValidateAntiForgeryToken, Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create(
        [Bind("Titre,Auteur,AnneePublication,Disponible,Isbn,NombreExemplaires,NombreDisponibles")] Livre livre)
    {
        ModelState.ValiderExemplaires(livre);
        if (!ModelState.IsValid) return View(livre);

        _context.Add(livre);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit(int? id)
    {
        if (id is null) return NotFound();

        var livre = await _context.Livres.FindAsync(id);
        if (livre is null) return NotFound();

        return View(livre);
    }

    [HttpPost, ValidateAntiForgeryToken, Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit(int id,
        [Bind("Id,Titre,Auteur,AnneePublication,Disponible,Isbn,NombreExemplaires,NombreDisponibles")] Livre livre)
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

    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int? id)
    {
        if (id is null) return NotFound();

        var livre = await _context.Livres.AsNoTracking().FirstOrDefaultAsync(l => l.Id == id);
        if (livre is null) return NotFound();

        return View(livre);
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken, Authorize(Roles = "Admin")]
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
}