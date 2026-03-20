using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace Token.Models;

public partial class TokenContext : DbContext
{
    public TokenContext()
    {
    }

    public TokenContext(DbContextOptions<TokenContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Employee> Employees { get; set; }

    public virtual DbSet<Manager> Managers { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=localhost\\SQLEXPRESS;Database=Token;Trusted_Connection=True;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Employee>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Employee__3214EC0760819A60");

            entity.HasIndex(e => e.EmployeeUserName, "UQ__Employee__89DFCFF8D47AF2EB").IsUnique();

            entity.Property(e => e.EmployeePassword)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.EmployeeUserName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Role)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.HasOne(d => d.Manager).WithMany(p => p.Employees)
                .HasForeignKey(d => d.ManagerId)
                .HasConstraintName("FK_Manager_Employees");
        });

        modelBuilder.Entity<Manager>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Manager__3214EC07785F2364");

            entity.ToTable("Manager");

            entity.HasIndex(e => e.ManagerUserName, "UQ__Manager__93B33762B218E6EB").IsUnique();

            entity.Property(e => e.Department)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.ManagerName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.ManagerPassword)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.ManagerUserName)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
