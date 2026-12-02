using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using tpsecurite.Models;

namespace tpsecurite.Models;

public class Livre
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Le titre est obligatoire.")]
    [StringLength(200, ErrorMessage = "Le titre ne doit pas dépasser 200 caractères.")]
    [Display(Name = "Titre")]
    public string Titre { get; set; } = string.Empty;

    [Required(ErrorMessage = "L'auteur est obligatoire.")]
    [StringLength(150, ErrorMessage = "L'auteur ne doit pas dépasser 150 caractères.")]
    [Display(Name = "Auteur")]
    public string Auteur { get; set; } = string.Empty;

    [AnneePublication]
    [Display(Name = "Année de publication")]
    public int? AnneePublication { get; set; }

    [Display(Name = "Disponible au prêt")]
    public bool Disponible { get; set; } = true;

    [StringLength(20)]
    [Display(Name = "ISBN")]
    public string? Isbn { get; set; }

    [Range(0, 10000, ErrorMessage = "Valeur invalide.")]
    [Display(Name = "Nombre d'exemplaires")]
    public int NombreExemplaires { get; set; } = 1;

    [Range(0, 10000, ErrorMessage = "Valeur invalide.")]
    [Display(Name = "Exemplaires disponibles")]
    public int NombreDisponibles { get; set; } = 1;
}

public static class LivreValidation
{
    public static void ValiderExemplaires(this ModelStateDictionary modelState, Livre livre)
    {
        if (livre.NombreDisponibles > livre.NombreExemplaires)
        {
            modelState.AddModelError(nameof(Livre.NombreDisponibles),
                "Les exemplaires disponibles ne peuvent pas dépasser le nombre d'exemplaires.");
        }
    }
}