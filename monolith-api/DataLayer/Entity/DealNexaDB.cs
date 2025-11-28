using System;
using System.Collections.Generic;
using DataLayer.Entity.Models;
using Microsoft.EntityFrameworkCore;

namespace DataLayer.Entity;

internal partial class DealNexaDB : DbContext
{
    public DealNexaDB()
    {
    }

    public DealNexaDB(DbContextOptions<DealNexaDB> options)
        : base(options)
    {
    }

    public virtual DbSet<Migrations> Migrations { get; set; }

    public virtual DbSet<User> User { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        => optionsBuilder.UseNpgsql("Name=dealnexa-monolith");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder
            .HasPostgresExtension("fuzzystrmatch")
            .HasPostgresExtension("postgis");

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

            entity.ToTable("user", tb => tb.HasComment("Created user table for DealNexa application"));

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
