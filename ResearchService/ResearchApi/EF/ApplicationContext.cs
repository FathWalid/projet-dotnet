using Microsoft.EntityFrameworkCore;
using WebApplication1.Models;

namespace WebApplication1.EF
{
    public class ApplicationContext : DbContext
    {
        public ApplicationContext(DbContextOptions<ApplicationContext> options)
            : base(options)
        {
        }

        public DbSet<Laboratoire> Laboratoires { get; set; }
        public DbSet<Equipe> Equipes { get; set; }
        public DbSet<Chercheur> Chercheurs { get; set; }
        public DbSet<Periode> Periodes { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configuration Laboratoire
            modelBuilder.Entity<Laboratoire>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Nom).IsRequired().HasMaxLength(200);
                entity.Property(e => e.Description).HasMaxLength(500);
                entity.Property(e => e.Adresse).HasMaxLength(200);
                entity.Property(e => e.Directeur).HasMaxLength(100);
                entity.HasMany(e => e.Equipes)
                      .WithOne(e => e.Laboratoire)
                      .HasForeignKey(e => e.IdLaboratoire)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // Configuration Equipe
            modelBuilder.Entity<Equipe>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Nom).IsRequired().HasMaxLength(200);
                entity.Property(e => e.Description).HasMaxLength(500);
                entity.HasOne(e => e.Laboratoire)
                      .WithMany(l => l.Equipes)
                      .HasForeignKey(e => e.IdLaboratoire)
                      .OnDelete(DeleteBehavior.Restrict);
                entity.HasMany(e => e.Chercheurs)
                      .WithOne(c => c.Equipe)
                      .HasForeignKey(c => c.IdEquipe)
                      .OnDelete(DeleteBehavior.SetNull);
            });

            // Configuration Chercheur
            modelBuilder.Entity<Chercheur>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Nom).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Prenom).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Email).HasMaxLength(200);
                entity.Property(e => e.Grade).HasMaxLength(50);
                entity.Property(e => e.Gender).HasMaxLength(20);
                entity.HasOne(e => e.Equipe)
                      .WithMany(eq => eq.Chercheurs)
                      .HasForeignKey(e => e.IdEquipe)
                      .OnDelete(DeleteBehavior.SetNull);
                entity.HasMany(e => e.Periodes)
                      .WithOne(p => p.Chercheur)
                      .HasForeignKey(p => p.IdChercheur)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // Configuration Periode
            modelBuilder.Entity<Periode>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Role).HasMaxLength(100);
                entity.HasOne(e => e.Chercheur)
                      .WithMany(c => c.Periodes)
                      .HasForeignKey(e => e.IdChercheur)
                      .OnDelete(DeleteBehavior.Cascade);
                entity.HasOne(e => e.Equipe)
                      .WithMany()
                      .HasForeignKey(e => e.IdEquipe)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // Indexes
            modelBuilder.Entity<Chercheur>()
                .HasIndex(c => c.Email)
                .HasDatabaseName("IX_Chercheurs_Email");

            modelBuilder.Entity<Periode>()
                .HasIndex(p => new { p.IdChercheur, p.IdEquipe })
                .HasDatabaseName("IX_Periodes_Chercheur_Equipe");
        }
    }
}
