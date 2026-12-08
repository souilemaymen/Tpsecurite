using System.ComponentModel.DataAnnotations;

namespace tpsecurite.Models;

public class LivreInput
{
    [Required, StringLength(200)]
    public string Titre { get; set; } = string.Empty;

    [Required, StringLength(150)]
    public string Auteur { get; set; } = string.Empty;

    [AnneePublication]
    public int? AnneePublication { get; set; }

    public bool Disponible { get; set; } = true;

    [StringLength(20)]
    public string? Isbn { get; set; }

    [Range(0, 10000)]
    public int NombreExemplaires { get; set; } = 1;

    [Range(0, 10000)]
    public int NombreDisponibles { get; set; } = 1;
}