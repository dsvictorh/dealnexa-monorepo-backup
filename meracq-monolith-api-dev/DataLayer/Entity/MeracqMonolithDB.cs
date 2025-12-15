using System;
using System.Collections.Generic;
using DataLayer.Entity.Models;
using Microsoft.EntityFrameworkCore;

namespace DataLayer.Entity;

internal partial class MeracqMonolithDB : DbContext
{
    public MeracqMonolithDB()
    {
    }

    public MeracqMonolithDB(DbContextOptions<MeracqMonolithDB> options)
        : base(options)
    {
    }

    public virtual DbSet<Migrations> Migrations { get; set; }

    public virtual DbSet<User> User { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        => optionsBuilder.UseNpgsql("Name=meracq-monolith-db");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Migrations>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("migrations_pkey");

            entity.ToTable("migrations");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Name)
                .HasMaxLength(255)
                .HasColumnName("name");
            entity.Property(e => e.RunOn)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("run_on");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("pk_user");

            entity.ToTable("user");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
