using System.ComponentModel.DataAnnotations;

namespace BiblioApp.Models;

public class Emprunt
{
    public int Id { get; set; }

    [Required, MaxLength(100)]
    [Display(Name = "Nom de l'emprunteur")]
    public string NomEmprunteur { get; set; }

    [Required]
    [EmailAddress]
    [Display(Name = "Email de l'emprunteur")]
    public string EmailEmprunteur { get; set; }

    [Display(Name = "Date d'emprunt")]
    [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
    public DateTime DateEmprunt { get; set; } = DateTime.Now;

    [Required]
    [Display(Name = "Date limite de retour")]
    [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
    public DateTime DateLimite { get; set; }

    [Display(Name = "Date de retour")]
    [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
    public DateTime? DateRetour { get; set; }

    public int LivreId { get; set; }

    public Livre? Livre { get; set; }

    // ── Computed helpers ──────────────────────────────────────────
    public bool EstEnRetard =>
        DateRetour == null && DateTime.Now > DateLimite;

    public bool EcheanceProche =>
        DateRetour == null &&
        DateTime.Now <= DateLimite &&
        (DateLimite - DateTime.Now).TotalDays <= 3;
}