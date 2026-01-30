using Microsoft.EntityFrameworkCore;
using WebApplication2.Models;

namespace WebApplication2.EF
{
    public class ApplicationDbContext : DbContext
    {
        // Constructeur pour injection de DbContextOptions
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // DbSets pour chaque entité
        public DbSet<Publication> Publications { get; set; }
        public DbSet<Article> Articles { get; set; }
        public DbSet<Chapitre> Chapitres { get; set; }
        public DbSet<Communication> Communications { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configuration de l'heritage Table-Per-Hierarchy (TPH)
            // Toutes les classes derivees seront dans la meme table avec un Discriminator
            modelBuilder.Entity<Publication>()
                .HasDiscriminator<string>("Discriminator")
                .HasValue<Publication>("Publication")
                .HasValue<Article>("Article")
                .HasValue<Chapitre>("Chapitre")
                .HasValue<Communication>("Communication");

            // Configuration des contraintes et index
            modelBuilder.Entity<Publication>()
                .HasIndex(p => p.IdChercheur)
                .HasDatabaseName("IX_Publications_IdChercheur");

            modelBuilder.Entity<Publication>()
                .HasIndex(p => p.PublishedAt)
                .HasDatabaseName("IX_Publications_PublishedAt");

            // Configuration des proprietes requises
            modelBuilder.Entity<Publication>()
                .Property(p => p.Title)
                .IsRequired()
                .HasMaxLength(500);

            modelBuilder.Entity<Publication>()
                .Property(p => p.PublishedAt)
                .IsRequired();

            modelBuilder.Entity<Publication>()
                .Property(p => p.IdChercheur)
                .IsRequired();
        }
    }
}
