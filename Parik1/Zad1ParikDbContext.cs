using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace Parik1;

public partial class Zad1ParikDbContext : DbContext
{
    public Zad1ParikDbContext()
    {
    }

    public Zad1ParikDbContext(DbContextOptions<Zad1ParikDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Appointment> Appointments { get; set; }

    public virtual DbSet<Hairstyle> Hairstyles { get; set; }

    public virtual DbSet<Master> Masters { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=(localdb)\\mssqllocaldb;Database=Zad1ParikDb;Trusted_Connection=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Appointment>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Appointm__3214EC074FDD759B");

            entity.Property(e => e.ClientName).HasMaxLength(255);

            entity.HasOne(d => d.Hairstyle).WithMany(p => p.Appointments)
                .HasForeignKey(d => d.HairstyleId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("FK_Appointments_Hairstyles");

            entity.HasOne(d => d.Master).WithMany(p => p.Appointments)
                .HasForeignKey(d => d.MasterId)
                .HasConstraintName("FK_Appointments_Masters");
        });

        modelBuilder.Entity<Hairstyle>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Hairstyl__3214EC07A1BE3E84");

            entity.Property(e => e.Name).HasMaxLength(255);
            entity.Property(e => e.Price).HasColumnType("decimal(18, 2)");
        });

        modelBuilder.Entity<Master>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Masters__3214EC0743B718F7");

            entity.Property(e => e.Name).HasMaxLength(255);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
