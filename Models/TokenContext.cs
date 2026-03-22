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
        => optionsBuilder.UseSqlServer("Server=tcp:vardhanserver.database.windows.net,1433;Initial Catalog=vardhanDB;User ID=vardhanadmin;Password=lUCKY@16;Encrypt=True;TrustServerCertificate=True;Connection Timeout=120;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Employee>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Employee__3214EC0739F5369D");

            entity.HasOne(d => d.Manager).WithMany(p => p.Employees).HasConstraintName("FK_Employees_Manager");
        });

        modelBuilder.Entity<Manager>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Manager__3214EC07EDB38409");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
