using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace Project_v.Models;

public partial class SmartStudyContext : DbContext
{
    public SmartStudyContext()
    {
    }

    public SmartStudyContext(DbContextOptions<SmartStudyContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Admin> Admins { get; set; }

    public virtual DbSet<Bulletin> Bulletins { get; set; }

    public virtual DbSet<EmploiDuTemp> EmploiDuTemps { get; set; }

    public virtual DbSet<Etudiant> Etudiants { get; set; }

    public virtual DbSet<Exercice> Exercices { get; set; }

    public virtual DbSet<Groupe> Groupes { get; set; }

    public virtual DbSet<Note> Notes { get; set; }

    public virtual DbSet<Professeur> Professeurs { get; set; }
    
    public virtual DbSet<Question> Questions { get; set; }

    public virtual DbSet<Choix> Choix { get; set; }

    public virtual DbSet<Seance> Seances { get; set; }

    public virtual DbSet<Soumission> Soumissions { get; set; }

    public virtual DbSet<StatutBulletin> StatutBulletins { get; set; }

    public virtual DbSet<StatutSoumission> StatutSoumissions { get; set; }

    public virtual DbSet<Utilisateur> Utilisateurs { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=HOUSSAM\\SQLEXPRESS;Database=SmartStudyDBNV;Trusted_Connection=True;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Admin>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Admin__3214EC072CD35054");

            entity.ToTable("Admin");

            entity.Property(e => e.Id).ValueGeneratedNever();

            entity.HasOne(d => d.IdNavigation).WithOne(p => p.Admin)
                .HasForeignKey<Admin>(d => d.Id)
                .HasConstraintName("FK_Admin_Utilisateur");
        });

        modelBuilder.Entity<Bulletin>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Bulletin__3214EC0714B7464D");

            entity.ToTable("Bulletin");

            entity.Property(e => e.DateGeneration).HasColumnType("datetime");

            entity.HasOne(d => d.Admin).WithMany(p => p.Bulletins)
                .HasForeignKey(d => d.AdminId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Bulletin_Admin");

            entity.HasOne(d => d.Etudiant).WithMany(p => p.Bulletins)
                .HasForeignKey(d => d.EtudiantId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Bulletin_Etud");

            entity.HasOne(d => d.StatutNavigation).WithMany(p => p.Bulletins)
                .HasForeignKey(d => d.Statut)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Bulletin_Statut");
        });

        modelBuilder.Entity<EmploiDuTemp>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__EmploiDu__3214EC07AD63C1C8");

            entity.HasOne(d => d.Admin).WithMany(p => p.EmploiDuTemps)
                .HasForeignKey(d => d.AdminId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Emploi_Admin");

            entity.HasOne(d => d.Groupe).WithMany(p => p.EmploiDuTemps)
                .HasForeignKey(d => d.GroupeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Emploi_Groupe");
        });

        modelBuilder.Entity<Etudiant>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Etudiant__3214EC075FFAD234");

            entity.ToTable("Etudiant");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Matricule)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.HasOne(d => d.Groupe).WithMany(p => p.Etudiants)
                .HasForeignKey(d => d.GroupeId)
                .HasConstraintName("FK_Etudiant_Groupe");

            entity.HasOne(d => d.IdNavigation).WithOne(p => p.Etudiant)
                .HasForeignKey<Etudiant>(d => d.Id)
                .HasConstraintName("FK_Etudiant_Utilisateur");
        });

        modelBuilder.Entity<Exercice>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Exercice__3214EC07D570B790");

            entity.ToTable("Exercice");

            entity.Property(e => e.DateLimite).HasColumnType("datetime");
            entity.Property(e => e.DatePublication).HasColumnType("datetime");
            entity.Property(e => e.Description).HasColumnType("text");
            entity.Property(e => e.Titre)
                .HasMaxLength(200)
                .IsUnicode(false);

            entity.HasOne(d => d.Groupe).WithMany(p => p.Exercices)
                .HasForeignKey(d => d.GroupeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Exercice_Groupe");

            entity.HasOne(d => d.Professeur).WithMany(p => p.Exercices)
                .HasForeignKey(d => d.ProfesseurId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Exercice_Prof");
        });

        modelBuilder.Entity<Groupe>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Groupe__3214EC071B5392E7");

            entity.ToTable("Groupe");

            entity.Property(e => e.Annee)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Nom)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Note>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Note__3214EC07968343E1");

            entity.ToTable("Note");

            entity.HasOne(d => d.Bulletin).WithMany(p => p.Notes)
                .HasForeignKey(d => d.BulletinId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Note_Bulletin");

            entity.HasOne(d => d.Etudiant).WithMany(p => p.Notes)
                .HasForeignKey(d => d.EtudiantId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Note_Etudiant");
        });

        modelBuilder.Entity<Professeur>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Professe__3214EC073F8AB3A2");

            entity.ToTable("Professeur");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Specialite)
                .HasMaxLength(100)
                .IsUnicode(false);

            entity.HasOne(d => d.IdNavigation).WithOne(p => p.Professeur)
                .HasForeignKey<Professeur>(d => d.Id)
                .HasConstraintName("FK_Professeur_Utilisateur");
        });

        modelBuilder.Entity<Seance>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Seance__3214EC070907DDA1");

            entity.ToTable("Seance");

            entity.Property(e => e.HeureDebut)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.HeureFin)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.JourSemaine)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.Salle)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.HasOne(d => d.EmploiDuTemps).WithMany(p => p.Seances)
                .HasForeignKey(d => d.EmploiDuTempsId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Seance_Emploi");

            entity.HasOne(d => d.Professeur).WithMany(p => p.Seances)
                .HasForeignKey(d => d.ProfesseurId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Seance_Prof");
        });

        modelBuilder.Entity<Soumission>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Soumissi__3214EC072F8CC3CF");

            entity.ToTable("Soumission");

            entity.Property(e => e.DateSoumission).HasColumnType("datetime");
            entity.Property(e => e.FichierPath)
                .HasMaxLength(500)
                .IsUnicode(false);

            entity.HasOne(d => d.Etudiant).WithMany(p => p.Soumissions)
                .HasForeignKey(d => d.EtudiantId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Soumission_Etudiant");

            entity.HasOne(d => d.Exercice).WithMany(p => p.Soumissions)
                .HasForeignKey(d => d.ExerciceId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Soumission_Exo");

            entity.HasOne(d => d.StatutNavigation).WithMany(p => p.Soumissions)
                .HasForeignKey(d => d.Statut)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Soumission_Statut");
        });

        modelBuilder.Entity<StatutBulletin>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__StatutBu__3214EC07F39B5EE4");

            entity.ToTable("StatutBulletin");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Nom)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<StatutSoumission>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__StatutSo__3214EC07F702A114");

            entity.ToTable("StatutSoumission");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Nom)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Utilisateur>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Utilisat__3214EC0736A196EE");

            entity.ToTable("Utilisateur");

            entity.Property(e => e.Email)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.MotDePasseHash)
                .HasMaxLength(300)
                .IsUnicode(false);
            entity.Property(e => e.Prenom)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Question>(entity =>
        {
            entity.ToTable("Question");
            entity.Property(e => e.Texte).HasColumnType("text");

            entity.HasOne(d => d.Exercice).WithMany(p => p.Questions)
                .HasForeignKey(d => d.ExerciceId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_Question_Exercice");
        });

        modelBuilder.Entity<Choix>(entity =>
        {
            entity.ToTable("Choix");
            entity.Property(e => e.Texte).HasMaxLength(500).IsUnicode(false);

            entity.HasOne(d => d.Question).WithMany(p => p.Choix)
                .HasForeignKey(d => d.QuestionId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_Choix_Question");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
