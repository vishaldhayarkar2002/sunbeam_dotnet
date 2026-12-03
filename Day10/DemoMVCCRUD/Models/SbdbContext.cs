using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace DemoMVCCRUD.Models;

public partial class SbdbContext : DbContext
{
    public SbdbContext()
    {
    }

    public SbdbContext(DbContextOptions<SbdbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Employee> Employees { get; set; }

    public virtual DbSet<Subject> Subjects { get; set; }

    public virtual DbSet<Trainer> Trainers { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        => optionsBuilder.UseSqlServer("Data Source=(LocalDB)\\MSSQLLocalDB;Initial Catalog=SBDB;Integrated Security=True;Encrypt=True");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Employee>(entity =>
        {
            entity.HasKey(e => e.No);

            entity.ToTable("Employee");

            entity.Property(e => e.Address).HasMaxLength(100);
            entity.Property(e => e.Name).HasMaxLength(50);
        });

        modelBuilder.Entity<Subject>(entity =>
        {
            entity.ToTable("Subject");

            entity.Property(e => e.SubjectId).HasColumnName("SubjectID");
            entity.Property(e => e.SubjectName).HasMaxLength(50);

            entity.HasMany(d => d.TrainersTrainers).WithMany(p => p.SubjectsSubjects)
                .UsingEntity<Dictionary<string, object>>(
                    "SubjectTrainer",
                    r => r.HasOne<Trainer>().WithMany().HasForeignKey("TrainersTrainerId"),
                    l => l.HasOne<Subject>().WithMany().HasForeignKey("SubjectsSubjectId"),
                    j =>
                    {
                        j.HasKey("SubjectsSubjectId", "TrainersTrainerId");
                        j.ToTable("SubjectTrainer");
                        j.HasIndex(new[] { "TrainersTrainerId" }, "IX_SubjectTrainer_TrainersTrainerID");
                        j.IndexerProperty<int>("SubjectsSubjectId").HasColumnName("SubjectsSubjectID");
                        j.IndexerProperty<int>("TrainersTrainerId").HasColumnName("TrainersTrainerID");
                    });
        });

        modelBuilder.Entity<Trainer>(entity =>
        {
            entity.ToTable("Trainer");

            entity.Property(e => e.TrainerId).HasColumnName("TrainerID");
            entity.Property(e => e.TrainerName).HasMaxLength(50);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
