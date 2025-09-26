using Microsoft.EntityFrameworkCore;


namespace TP3.Models.EntityFramework;

public partial class SeriesDbContext : DbContext
{
    public SeriesDbContext(DbContextOptions<SeriesDbContext> options) : base(options) { }

    public DbSet<Serie> Series => Set<Serie>();
    public DbSet<Utilisateur> Utilisateurs => Set<Utilisateur>();
    public DbSet<Notation> Notations => Set<Notation>();

    
    public SeriesDbContext() { }
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder.UseNpgsql(
                "Host=localhost;Port=5432;Database=seriesdb;Username=postgres;Password=postgres"
            );
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        
        modelBuilder.HasDefaultSchema("public");

        
        modelBuilder.Entity<Serie>()
            .HasIndex(s => s.Titre)
            .HasDatabaseName("ix_t_e_serie_ser_titre");

        
        modelBuilder.Entity<Utilisateur>()
            .HasIndex(u => u.Mail).IsUnique();
            


        modelBuilder.Entity<Notation>()
            .HasKey(n => new { n.UtilisateurId, n.SerieId });

        modelBuilder.Entity<Notation>()
            .HasOne(n => n.UtilisateurNotant)
            .WithMany(u => u.NotesUtilisateur)
            .HasForeignKey(n => n.UtilisateurId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Notation>()
            .HasOne(n => n.SerieNotee)
            .WithMany(s => s.NotesSerie)
            .HasForeignKey(n => n.SerieId)
            .OnDelete(DeleteBehavior.Restrict);

        
        modelBuilder.Entity<Notation>()
            .HasIndex(n => n.SerieId);
        modelBuilder.Entity<Utilisateur>(entity =>
        {
            
            entity.Property(u => u.Pays)
                  .HasDefaultValue("France");

            
            entity.Property(u => u.DateCreation)
                  .HasColumnType("date")
                  .HasDefaultValueSql("now()"); 
        });
    }
}
