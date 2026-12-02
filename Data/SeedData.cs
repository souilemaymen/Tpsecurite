using tpsecurite.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace tpsecurite.Data;

public static class SeedData
{
    private static readonly (string Email, string Password, string Role)[] DemoUsers =
    {
        ("admin@biblioapp.local",   "Admin@123456",   RoleInitializer.Admin),
        ("biblio@biblioapp.local",  "Biblio@123456",  RoleInitializer.Bibliothecaire),
        ("membre@biblioapp.local",  "Membre@123456",  RoleInitializer.Membre),
        ("lecteur@biblioapp.local", "Lecteur@123456", RoleInitializer.Lecteur),
    };

    public static async Task InitializeAsync(IServiceProvider services)
    {
        var userManager = services.GetRequiredService<UserManager<IdentityUser>>();
        var context = services.GetRequiredService<ApplicationDbContext>();

        foreach (var (email, password, role) in DemoUsers)
        {
            var user = await userManager.FindByEmailAsync(email);

            if (user is null)
            {
                user = new IdentityUser { UserName = email, Email = email, EmailConfirmed = true };
                var result = await userManager.CreateAsync(user, password);
                if (!result.Succeeded)
                    throw new InvalidOperationException(
                        $"Création du compte {email} impossible : " +
                        string.Join(", ", result.Errors.Select(e => e.Description)));
            }

            if (!await userManager.IsInRoleAsync(user, role))
                await userManager.AddToRoleAsync(user, role);
        }

        if (!await context.Livres.AnyAsync())
        {
            context.Livres.AddRange(
                new Livre { Titre = "Le Petit Prince", Auteur = "Antoine de Saint-Exupéry", AnneePublication = 1943, Disponible = true, Isbn = "9782070612758", NombreExemplaires = 3, NombreDisponibles = 3 },
                new Livre { Titre = "Les Misérables", Auteur = "Victor Hugo", AnneePublication = 1862, Disponible = true, Isbn = "9782253096344", NombreExemplaires = 2, NombreDisponibles = 1 },
                new Livre { Titre = "L'Étranger", Auteur = "Albert Camus", AnneePublication = 1942, Disponible = false, Isbn = "9782070360024", NombreExemplaires = 2, NombreDisponibles = 0 });
            await context.SaveChangesAsync();
        }
    }
}