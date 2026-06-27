using System.ComponentModel.DataAnnotations;

namespace BiblioApp.Models;

public class Livre
{
    public int Id { get; set; }

    [Required]
    public string Titre { get; set; }

    [Required, StringLength(13)]
    public string ISBN { get; set; }

    [Range(1500, 2100)]
    public int AnneePublication { get; set; }

    //clé étrangère
    public int AuteurId { get; set; }

    //pour la navigation
    public Auteur? Auteur { get; set; }

    //pour la navigation
    public ICollection<Emprunt> Emprunts { get; set; } = new List<Emprunt>();

    //propriété calculée à ne pas enregitrer dans la base de données
    public bool EstDisponible => Emprunts == null || !Emprunts.Any(e => e.DateRetour == null);
}