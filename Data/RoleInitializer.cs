using Microsoft.AspNetCore.Identity;

namespace tpsecurite.Data;

public static class RoleInitializer
{
    public const string Admin = "Admin";
    public const string Bibliothecaire = "Bibliothecaire";
    public const string Membre = "Membre";
    public const string Lecteur = "Lecteur";

    public static readonly string[] Roles = { Admin, Bibliothecaire, Membre, Lecteur };

    public static async Task InitializeAsync(IServiceProvider services)
    {
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();

        foreach (var role in Roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                var result = await roleManager.CreateAsync(new IdentityRole(role));
                if (!result.Succeeded)
                    throw new InvalidOperationException(
                        $"Création du rôle {role} impossible : " +
                        string.Join(", ", result.Errors.Select(e => e.Description)));
            }
        }
    }
}
