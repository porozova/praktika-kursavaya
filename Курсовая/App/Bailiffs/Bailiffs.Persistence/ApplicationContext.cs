using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Bailiffs.Domain;

namespace Bailiffs.Persistence;

public partial class ApplicationContext : DbContext
{
    public ApplicationContext()
    {
    }

    public ApplicationContext(DbContextOptions<ApplicationContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Bailiff> Bailiffs { get; set; }

    public virtual DbSet<Debtor> Debtors { get; set; }

    public virtual DbSet<DebtorProperty> DebtorProperties { get; set; }

    public virtual DbSet<EnforcementAction> EnforcementActions { get; set; }

    public virtual DbSet<EnforcementCase> EnforcementCases { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        => optionsBuilder.UseNpgsql("Host=localhost;Database=bailiffs_db;Username=app;Password=123456789");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Bailiff>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("bailiffs_pkey");

            entity.ToTable("bailiffs", "app");

            entity.Property(e => e.Id)
                .HasDefaultValueSql("nextval('bailiffs_id_seq'::regclass)")
                .HasColumnName("id");
            entity.Property(e => e.Department)
                .HasMaxLength(100)
                .HasColumnName("department");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("is_active");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("name");
            entity.Property(e => e.Rank)
                .HasMaxLength(50)
                .HasColumnName("rank");
        });

        modelBuilder.Entity<Debtor>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("debtors_pkey");

            entity.ToTable("debtors", "app");

            entity.Property(e => e.Id)
                .HasDefaultValueSql("nextval('debtors_id_seq'::regclass)")
                .HasColumnName("id");
            entity.Property(e => e.Address).HasColumnName("address");
            entity.Property(e => e.FullName)
                .HasMaxLength(100)
                .HasColumnName("full_name");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("is_active");
            entity.Property(e => e.Passport)
                .HasMaxLength(20)
                .HasColumnName("passport");
            entity.Property(e => e.Phone)
                .HasMaxLength(20)
                .HasColumnName("phone");
        });

        modelBuilder.Entity<DebtorProperty>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("debtor_property_pkey");

            entity.ToTable("debtor_property", "app");

            entity.Property(e => e.Id)
                .HasDefaultValueSql("nextval('debtor_property_id_seq'::regclass)")
                .HasColumnName("id");
            entity.Property(e => e.DebtorId).HasColumnName("debtor_id");
            entity.Property(e => e.Description).HasColumnName("description");
            entity.Property(e => e.EstimatedValue)
                .HasPrecision(12, 2)
                .HasColumnName("estimated_value");
            entity.Property(e => e.IsArrested)
                .HasDefaultValue(false)
                .HasColumnName("is_arrested");
            entity.Property(e => e.PropertyType)
                .HasMaxLength(100)
                .HasColumnName("property_type");

            entity.HasOne(d => d.Debtor).WithMany(p => p.DebtorProperties)
                .HasForeignKey(d => d.DebtorId)
                .HasConstraintName("debtor_property_debtor_id_fkey");
        });

        modelBuilder.Entity<EnforcementAction>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("enforcement_actions_pkey");

            entity.ToTable("enforcement_actions", "app");

            entity.Property(e => e.Id)
                .HasDefaultValueSql("nextval('enforcement_actions_id_seq'::regclass)")
                .HasColumnName("id");
            entity.Property(e => e.ActionDate).HasColumnName("action_date");
            entity.Property(e => e.ActionType)
                .HasMaxLength(100)
                .HasColumnName("action_type");
            entity.Property(e => e.CaseId).HasColumnName("case_id");
            entity.Property(e => e.Description).HasColumnName("description");
            entity.Property(e => e.Result).HasColumnName("result");

            entity.HasOne(d => d.Case).WithMany(p => p.EnforcementActions)
                .HasForeignKey(d => d.CaseId)
                .HasConstraintName("enforcement_actions_case_id_fkey");
        });

        modelBuilder.Entity<EnforcementCase>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("enforcement_cases_pkey");

            entity.ToTable("enforcement_cases", "app");

            entity.Property(e => e.Id)
                .HasDefaultValueSql("nextval('enforcement_cases_id_seq'::regclass)")
                .HasColumnName("id");
            entity.Property(e => e.BailiffId).HasColumnName("bailiff_id");
            entity.Property(e => e.CaseDate).HasColumnName("case_date");
            entity.Property(e => e.CaseNumber)
                .HasMaxLength(50)
                .HasColumnName("case_number");
            entity.Property(e => e.DebtAmount)
                .HasPrecision(12, 2)
                .HasColumnName("debt_amount");
            entity.Property(e => e.DebtorId).HasColumnName("debtor_id");
            entity.Property(e => e.Status)
                .HasMaxLength(50)
                .HasDefaultValueSql("'в работе'::character varying")
                .HasColumnName("status");

            entity.HasOne(d => d.Bailiff).WithMany(p => p.EnforcementCases)
                .HasForeignKey(d => d.BailiffId)
                .HasConstraintName("enforcement_cases_bailiff_id_fkey");

            entity.HasOne(d => d.Debtor).WithMany(p => p.EnforcementCases)
                .HasForeignKey(d => d.DebtorId)
                .HasConstraintName("enforcement_cases_debtor_id_fkey");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
