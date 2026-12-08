using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using tpsecurite.Data;
using tpsecurite.Models;

namespace tpsecurite.Controllers.Api;

[ApiController]
[Route("api/livres")]
[IgnoreAntiforgeryToken]
[Authorize]
public class LivresApiController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public LivresApiController(ApplicationDbContext context) => _context = context;

    // Lecture publique
    [HttpGet]
    [AllowAnonymous]
    public async Task<ActionResult<IEnumerable<Livre>>> GetAll() =>
        Ok(await _context.Livres.AsNoTracking().OrderBy(l => l.Titre).ToListAsync());

    [HttpGet("{id:int}")]
    [AllowAnonymous]
    public async Task<ActionResult<Livre>> GetById(int id)
    {
        var livre = await _context.Livres.AsNoTracking().FirstOrDefaultAsync(l => l.Id == id);
        return livre is null ? NotFound() : Ok(livre);
    }

    // Écriture réservée à l'Admin
    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<Livre>> Create([FromBody] LivreInput input)
    {
        var livre = Map(new Livre(), input);
        ModelState.ValiderExemplaires(livre);
        if (!ModelState.IsValid) return ValidationProblem(ModelState);

        _context.Livres.Add(livre);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = livre.Id }, livre);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Update(int id, [FromBody] LivreInput input)
    {
        var livre = await _context.Livres.FindAsync(id);
        if (livre is null) return NotFound();

        Map(livre, input);
        ModelState.ValiderExemplaires(livre);
        if (!ModelState.IsValid) return ValidationProblem(ModelState);

        await _context.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var livre = await _context.Livres.FindAsync(id);
        if (livre is null) return NotFound();

        _context.Livres.Remove(livre);
        await _context.SaveChangesAsync();
        return NoContent();
    }

    private static Livre Map(Livre livre, LivreInput input)
    {
        livre.Titre = input.Titre;
        livre.Auteur = input.Auteur;
        livre.AnneePublication = input.AnneePublication;
        livre.Disponible = input.Disponible;
        livre.Isbn = input.Isbn;
        livre.NombreExemplaires = input.NombreExemplaires;
        livre.NombreDisponibles = input.NombreDisponibles;
        return livre;
    }
}