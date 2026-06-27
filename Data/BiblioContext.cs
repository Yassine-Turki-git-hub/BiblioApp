using Microsoft.EntityFrameworkCore;
using BiblioApp.Models;
namespace BiblioApp.Data;
public class BiblioContext : DbContext
{
    public BiblioContext(DbContextOptions<BiblioContext> options) : base(options) { }
    public DbSet<Auteur> Auteurs { get; set; }
    public DbSet<Livre> Livres { get; set; }
    public DbSet<Emprunt> Emprunts { get; set; }
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Livre>()
            .HasOne(l => l.Auteur)
            .WithMany(a => a.Livres)
            .HasForeignKey(l => l.AuteurId)
            .OnDelete(DeleteBehavior.Restrict); // empêche cascade sur Livre
        modelBuilder.Entity<Emprunt>()
            .HasOne(e => e.Livre)
            .WithMany(l => l.Emprunts)
            .HasForeignKey(e => e.LivreId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}