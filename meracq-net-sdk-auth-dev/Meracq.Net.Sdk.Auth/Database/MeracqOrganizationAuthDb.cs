using System;
using System.Collections.Generic;
using Meracq.Net.Sdk.Auth.Database.Entities;
using Microsoft.EntityFrameworkCore;

namespace Meracq.Net.Sdk.Auth.Database;

public partial class MeracqOrganizationAuthDb : DbContext
{
    public MeracqOrganizationAuthDb(DbContextOptions<MeracqOrganizationAuthDb> options)
        : base(options)
    {
    }

    public virtual DbSet<AppUser> AppUser { get; set; }

    public virtual DbSet<Deal> Deal { get; set; }

    public virtual DbSet<DealPermission> DealPermission { get; set; }

    public virtual DbSet<DealUser> DealUser { get; set; }

    public virtual DbSet<DealUserPermission> DealUserPermission { get; set; }

    public virtual DbSet<Organization> Organization { get; set; }

    public virtual DbSet<OrganizationCompany> OrganizationCompany { get; set; }

    public virtual DbSet<OrganizationCompanyMember> OrganizationCompanyMember { get; set; }

    public virtual DbSet<OrganizationCompanyTeam> OrganizationCompanyTeam { get; set; }

    public virtual DbSet<OrganizationMember> OrganizationMember { get; set; }

    public virtual DbSet<OrganizationTeamMember> OrganizationTeamMember { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AppUser>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("pk_app_user");

            entity.ToTable("app_user");

            entity.HasIndex(e => e.AuthEmail, "ux_app_user_auth_email").IsUnique();

            entity.HasIndex(e => e.AuthId, "ux_app_user_auth_id").IsUnique();

            entity.HasIndex(e => e.Username, "ux_app_user_username").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.AuthEmail)
                .HasMaxLength(254)
                .HasColumnName("auth_email");
            entity.Property(e => e.AuthId)
                .HasMaxLength(512)
                .HasColumnName("auth_id");
            entity.Property(e => e.AuthName)
                .HasMaxLength(128)
                .HasColumnName("auth_name");
            entity.Property(e => e.Username)
                .HasMaxLength(50)
                .HasColumnName("username");
        });

        modelBuilder.Entity<Deal>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("pk_deal");

            entity.ToTable("deal");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CreatedOn)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_on");
            entity.Property(e => e.DealIndustryId).HasColumnName("deal_industry_id");
            entity.Property(e => e.DealPriorityId).HasColumnName("deal_priority_id");
            entity.Property(e => e.DealProgressId)
                .HasDefaultValue(1)
                .HasColumnName("deal_progress_id");
            entity.Property(e => e.DealStatusId)
                .HasDefaultValue(1)
                .HasColumnName("deal_status_id");
            entity.Property(e => e.EstimatedEbitda).HasColumnName("estimated_ebitda");
            entity.Property(e => e.EstimatedRevenue).HasColumnName("estimated_revenue");
            entity.Property(e => e.EvRangeHigh).HasColumnName("ev_range_high");
            entity.Property(e => e.EvRangeLow).HasColumnName("ev_range_low");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasColumnName("name");
            entity.Property(e => e.OrganizationCompanyId).HasColumnName("organization_company_id");
            entity.Property(e => e.OrganizationMemberId).HasColumnName("organization_member_id");
            entity.Property(e => e.PotentialEvRangeHigh).HasColumnName("potential_ev_range_high");
            entity.Property(e => e.PotentialEvRangeLow).HasColumnName("potential_ev_range_low");
            entity.Property(e => e.SellerName)
                .HasMaxLength(50)
                .HasColumnName("seller_name");
            entity.Property(e => e.TargetCloseDate).HasColumnName("target_close_date");

            entity.HasOne(d => d.OrganizationCompany).WithMany(p => p.Deal)
                .HasForeignKey(d => d.OrganizationCompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_deal_organization_company");

            entity.HasOne(d => d.OrganizationMember).WithMany(p => p.Deal)
                .HasForeignKey(d => d.OrganizationMemberId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_deal_organization_member");
        });

        modelBuilder.Entity<DealPermission>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("pk_deal_permission");

            entity.ToTable("deal_permission");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.DealPermissionCategoryId).HasColumnName("deal_permission_category_id");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasColumnName("name");
        });

        modelBuilder.Entity<DealUser>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("pk_deal_user");

            entity.ToTable("deal_user");

            entity.HasIndex(e => new { e.AppUserId, e.DealId }, "ux_deal_user_app_user_id_id_deal_id").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.AppUserId).HasColumnName("app_user_id");
            entity.Property(e => e.DealId).HasColumnName("deal_id");

            entity.HasOne(d => d.AppUser).WithMany(p => p.DealUser)
                .HasForeignKey(d => d.AppUserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_deal_user_app_user");

            entity.HasOne(d => d.Deal).WithMany(p => p.DealUser)
                .HasForeignKey(d => d.DealId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_deal_user_deal");
        });

        modelBuilder.Entity<DealUserPermission>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("pk_deal_user_permission");

            entity.ToTable("deal_user_permission");

            entity.HasIndex(e => new { e.DealUserId, e.DealPermissionId }, "ux_deal_user_permission_deal_user_id_deal_permission_id").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.DealPermissionId).HasColumnName("deal_permission_id");
            entity.Property(e => e.DealUserId).HasColumnName("deal_user_id");

            entity.HasOne(d => d.DealPermission).WithMany(p => p.DealUserPermission)
                .HasForeignKey(d => d.DealPermissionId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_deal_user_permission_deal_permission");

            entity.HasOne(d => d.DealUser).WithMany(p => p.DealUserPermission)
                .HasForeignKey(d => d.DealUserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_deal_user_permission_deal_user");
        });

        modelBuilder.Entity<Organization>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("pk_organization");

            entity.ToTable("organization");

            entity.HasIndex(e => e.Url, "ux_organization_url").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.ActiveSeats)
                .HasDefaultValue(1)
                .HasColumnName("active_seats");
            entity.Property(e => e.AppUserId).HasColumnName("app_user_id");
            entity.Property(e => e.CreatedOn)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_on");
            entity.Property(e => e.InactiveSeats).HasColumnName("inactive_seats");
            entity.Property(e => e.IsDeleted).HasColumnName("is_deleted");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasColumnName("name");
            entity.Property(e => e.Url)
                .HasMaxLength(50)
                .HasColumnName("url");

            entity.HasOne(d => d.AppUser).WithMany(p => p.Organization)
                .HasForeignKey(d => d.AppUserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_organization_app_user");
        });

        modelBuilder.Entity<OrganizationCompany>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("pk_company");

            entity.ToTable("organization_company");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.IsDeleted).HasColumnName("is_deleted");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasColumnName("name");
            entity.Property(e => e.OrganizationId).HasColumnName("organization_id");

            entity.HasOne(d => d.Organization).WithMany(p => p.OrganizationCompany)
                .HasForeignKey(d => d.OrganizationId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_company_organization");
        });

        modelBuilder.Entity<OrganizationCompanyMember>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("pk_company_member");

            entity.ToTable("organization_company_member");

            entity.HasIndex(e => new { e.OrganizationCompanyId, e.OrganizationMemberId }, "ux_company_member_organization_member_id_company_role_id").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.OrganizationCompanyId).HasColumnName("organization_company_id");
            entity.Property(e => e.OrganizationCompanyRoleId).HasColumnName("organization_company_role_id");
            entity.Property(e => e.OrganizationMemberId).HasColumnName("organization_member_id");

            entity.HasOne(d => d.OrganizationCompany).WithMany(p => p.OrganizationCompanyMember)
                .HasForeignKey(d => d.OrganizationCompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_organization_company_member_organization_company");

            entity.HasOne(d => d.OrganizationMember).WithMany(p => p.OrganizationCompanyMember)
                .HasForeignKey(d => d.OrganizationMemberId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_company_member_organization_member");
        });

        modelBuilder.Entity<OrganizationCompanyTeam>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("pk_company_team");

            entity.ToTable("organization_company_team");

            entity.HasIndex(e => new { e.OrganizationCompanyId, e.OrganizationTeamId }, "ux_company_team_company_id_organization_team_id").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.OrganizationCompanyId).HasColumnName("organization_company_id");
            entity.Property(e => e.OrganizationTeamId).HasColumnName("organization_team_id");

            entity.HasOne(d => d.OrganizationCompany).WithMany(p => p.OrganizationCompanyTeam)
                .HasForeignKey(d => d.OrganizationCompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_organization_company_team_organization_company");
        });

        modelBuilder.Entity<OrganizationMember>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("pk_organization_member");

            entity.ToTable("organization_member");

            entity.HasIndex(e => new { e.AppUserId, e.OrganizationId }, "ux_organization_member_app_user_id_organization_id").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.AppUserId).HasColumnName("app_user_id");
            entity.Property(e => e.IsSuspended).HasColumnName("is_suspended");
            entity.Property(e => e.OrganizationId).HasColumnName("organization_id");
            entity.Property(e => e.OrganizationRoleId).HasColumnName("organization_role_id");

            entity.HasOne(d => d.AppUser).WithMany(p => p.OrganizationMember)
                .HasForeignKey(d => d.AppUserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_organization_member_app_user");

            entity.HasOne(d => d.Organization).WithMany(p => p.OrganizationMember)
                .HasForeignKey(d => d.OrganizationId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_organization_member_organization");
        });

        modelBuilder.Entity<OrganizationTeamMember>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("pk_organization_team_member");

            entity.ToTable("organization_team_member");

            entity.HasIndex(e => new { e.OrganizationTeamId, e.OrganizationMemberId }, "ux_organization_team_member_organization_team_id_organization_m").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.OrganizationCompanyRoleId).HasColumnName("organization_company_role_id");
            entity.Property(e => e.OrganizationMemberId).HasColumnName("organization_member_id");
            entity.Property(e => e.OrganizationTeamId).HasColumnName("organization_team_id");

            entity.HasOne(d => d.OrganizationMember).WithMany(p => p.OrganizationTeamMember)
                .HasForeignKey(d => d.OrganizationMemberId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_organization_team_member_organization_member");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
