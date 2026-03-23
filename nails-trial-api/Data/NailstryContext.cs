using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using nails_trial_api.Models;

namespace nails_trial_api.Data;

public partial class NailstryContext : DbContext
{
    public NailstryContext()
    {
    }

    public NailstryContext(DbContextOptions<NailstryContext> options)
        : base(options)
    {
    }

    public virtual DbSet<AspNetRole> AspNetRoles { get; set; }

    public virtual DbSet<AspNetRoleClaim> AspNetRoleClaims { get; set; }

    public virtual DbSet<AspNetUser> AspNetUsers { get; set; }

    public virtual DbSet<AspNetUserClaim> AspNetUserClaims { get; set; }

    public virtual DbSet<AspNetUserLogin> AspNetUserLogins { get; set; }

    public virtual DbSet<AspNetUserToken> AspNetUserTokens { get; set; }

    public virtual DbSet<DateAgendedResume> DateAgendedResumes { get; set; }

    public virtual DbSet<DateServiceDetail> DateServiceDetails { get; set; }

    public virtual DbSet<Service> Services { get; set; }

    public virtual DbSet<ServicesSalon> ServicesSalons { get; set; }

    public virtual DbSet<categoriesService> categoriesServices { get; set; }

    public virtual DbSet<category> categories { get; set; }

    public virtual DbSet<product> products { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Data Source=DESKTOP-G7PI26O;Initial Catalog=nailstry;Integrated Security=True;Encrypt=False;Trust Server Certificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AspNetRole>(entity =>
        {
            entity.HasIndex(e => e.NormalizedName, "RoleNameIndex")
                .IsUnique()
                .HasFilter("([NormalizedName] IS NOT NULL)");

            entity.Property(e => e.Name).HasMaxLength(256);
            entity.Property(e => e.NormalizedName).HasMaxLength(256);
        });

        modelBuilder.Entity<AspNetRoleClaim>(entity =>
        {
            entity.HasIndex(e => e.RoleId, "IX_AspNetRoleClaims_RoleId");

            entity.HasOne(d => d.Role).WithMany(p => p.AspNetRoleClaims).HasForeignKey(d => d.RoleId);
        });

        modelBuilder.Entity<AspNetUser>(entity =>
        {
            entity.HasIndex(e => e.NormalizedEmail, "EmailIndex");

            entity.HasIndex(e => e.NormalizedUserName, "UserNameIndex")
                .IsUnique()
                .HasFilter("([NormalizedUserName] IS NOT NULL)");

            entity.Property(e => e.Email).HasMaxLength(256);
            entity.Property(e => e.NormalizedEmail).HasMaxLength(256);
            entity.Property(e => e.NormalizedUserName).HasMaxLength(256);
            entity.Property(e => e.UserName).HasMaxLength(256);

            entity.HasMany(d => d.Roles).WithMany(p => p.Users)
                .UsingEntity<Dictionary<string, object>>(
                    "AspNetUserRole",
                    r => r.HasOne<AspNetRole>().WithMany().HasForeignKey("RoleId"),
                    l => l.HasOne<AspNetUser>().WithMany().HasForeignKey("UserId"),
                    j =>
                    {
                        j.HasKey("UserId", "RoleId");
                        j.ToTable("AspNetUserRoles");
                        j.HasIndex(new[] { "RoleId" }, "IX_AspNetUserRoles_RoleId");
                    });
        });

        modelBuilder.Entity<AspNetUserClaim>(entity =>
        {
            entity.HasIndex(e => e.UserId, "IX_AspNetUserClaims_UserId");

            entity.HasOne(d => d.User).WithMany(p => p.AspNetUserClaims).HasForeignKey(d => d.UserId);
        });

        modelBuilder.Entity<AspNetUserLogin>(entity =>
        {
            entity.HasKey(e => new { e.LoginProvider, e.ProviderKey });

            entity.HasIndex(e => e.UserId, "IX_AspNetUserLogins_UserId");

            entity.Property(e => e.LoginProvider).HasMaxLength(128);
            entity.Property(e => e.ProviderKey).HasMaxLength(128);

            entity.HasOne(d => d.User).WithMany(p => p.AspNetUserLogins).HasForeignKey(d => d.UserId);
        });

        modelBuilder.Entity<AspNetUserToken>(entity =>
        {
            entity.HasKey(e => new { e.UserId, e.LoginProvider, e.Name });

            entity.Property(e => e.LoginProvider).HasMaxLength(128);
            entity.Property(e => e.Name).HasMaxLength(128);

            entity.HasOne(d => d.User).WithMany(p => p.AspNetUserTokens).HasForeignKey(d => d.UserId);
        });

        modelBuilder.Entity<DateAgendedResume>(entity =>
        {
            entity.HasKey(e => e.id_date).HasName("PK__DateAgen__95283FF4D003D9D1");

            entity.ToTable("DateAgendedResume");

            entity.HasIndex(e => e.datereserved, "IX_DateAgendedResume_DateReserved");

            entity.HasIndex(e => e.idissuer, "IX_DateAgendedResume_IdIssuer");

            entity.Property(e => e.created_at)
                .HasPrecision(0)
                .HasDefaultValueSql("(getdate())");
            entity.Property(e => e.datereserved).HasPrecision(0);
            entity.Property(e => e.status)
                .HasMaxLength(20)
                .HasDefaultValue("Pendiente");
            entity.Property(e => e.total_price).HasColumnType("decimal(10, 2)");

            entity.HasOne(d => d.idissuerNavigation).WithMany(p => p.DateAgendedResumes)
                .HasForeignKey(d => d.idissuer)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__DateAgend__idiss__787EE5A0");
        });

        modelBuilder.Entity<DateServiceDetail>(entity =>
        {
            entity.HasKey(e => e.id_detail).HasName("PK__DateServ__EA833808AECB9593");

            entity.HasIndex(e => e.id_date, "IX_DateServiceDetails_IdDate");

            entity.HasIndex(e => e.id_service, "IX_DateServiceDetails_IdService");

            entity.Property(e => e.notes).HasMaxLength(500);
            entity.Property(e => e.quantity).HasDefaultValue(1);
            entity.Property(e => e.service_price).HasColumnType("decimal(10, 2)");

            entity.HasOne(d => d.id_dateNavigation).WithMany(p => p.DateServiceDetails)
                .HasForeignKey(d => d.id_date)
                .HasConstraintName("FK__DateServi__id_da__02084FDA");

            entity.HasOne(d => d.id_serviceNavigation).WithMany(p => p.DateServiceDetails)
                .HasForeignKey(d => d.id_service)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__DateServi__id_se__02FC7413");
        });

        modelBuilder.Entity<Service>(entity =>
        {
            entity.HasKey(e => e.id_service).HasName("PK__Services__D06FB5A8E34F4CCF");

            entity.Property(e => e.created_at)
                .HasPrecision(0)
                .HasDefaultValueSql("(getdate())");
            entity.Property(e => e.description).HasMaxLength(500);
            entity.Property(e => e.is_active).HasDefaultValue(true);
            entity.Property(e => e.price).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.service_name).HasMaxLength(100);
        });

        modelBuilder.Entity<ServicesSalon>(entity =>
        {
            entity.HasKey(e => e.IdServices).HasName("PK__Services__2D329E13E54AF30C");

            entity.ToTable("ServicesSalon");

            entity.Property(e => e.PublicId).HasMaxLength(125);
            entity.Property(e => e.ServicesName).HasMaxLength(75);
            entity.Property(e => e.ServicesUrlImage).HasMaxLength(125);
            entity.Property(e => e.prices).HasColumnType("money");

            entity.HasOne(d => d.IdCategoryNavigation).WithMany(p => p.ServicesSalons)
                .HasForeignKey(d => d.IdCategory)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__ServicesS__IdCat__3E1D39E1");
        });

        modelBuilder.Entity<categoriesService>(entity =>
        {
            entity.HasKey(e => e.IdCategory).HasName("PK__categori__CBD74706964A547D");

            entity.Property(e => e.CategoryServiceName).HasMaxLength(50);
        });

        modelBuilder.Entity<category>(entity =>
        {
            entity.HasKey(e => e.id_category).HasName("PK__categori__E548B673358177F7");

            entity.Property(e => e.category_name).HasMaxLength(50);
        });

        modelBuilder.Entity<product>(entity =>
        {
            entity.HasKey(e => e.id_product).HasName("PK__products__BA39E84F046E2910");

            entity.HasIndex(e => e.productPublicId, "IX_products_PublicId").IsUnique();

            entity.Property(e => e.buyed_at).HasColumnType("money");
            entity.Property(e => e.productPublicId).HasMaxLength(125);
            entity.Property(e => e.product_name).HasMaxLength(75);
            entity.Property(e => e.product_url_image).HasMaxLength(125);
            entity.Property(e => e.sells_at).HasColumnType("money");

            entity.HasOne(d => d.id_categoryNavigation).WithMany(p => p.products)
                .HasForeignKey(d => d.id_category)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__products__id_cat__2BFE89A6");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
