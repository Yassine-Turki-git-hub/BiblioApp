using System.ComponentModel.DataAnnotations;

namespace BiblioApp.Models;

public class Auteur
{
    public int Id { get; set; }

    [Required, MaxLength(100)]
    public string Nom { get; set; }
    
    [Required, MaxLength(100)]
    public string Prenom { get; set; }

    [Display(Name = "Date de naissance")]
    [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}", ApplyFormatInEditMode = true)]
    public DateTime DateNaissance { get; set; }
    
    //pour la navigation
    public ICollection<Livre> Livres { get; set; } = new List<Livre>();

    //proprièté calculée non enregistrée dans la base de données
    public string NomComplet => $"{Prenom} {Nom}";
}