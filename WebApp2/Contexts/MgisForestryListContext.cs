using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using WebApp2.Models_leshoz;

namespace WebApp2.Contexts;

public partial class MgisForestryListContext : DbContext
{
    public MgisForestryListContext()
    {
    }

    public MgisForestryListContext(DbContextOptions<MgisForestryListContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Forestry> ForestryLists { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseNpgsql("Host=192.168.12.230;Username=postgres;Password=manager;Database=mgis_forestry_list", x => x.UseNetTopologySuite());

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Forestry>(entity =>
        {
            entity.HasKey(e => e.Code).HasName("forestry_list_pk");

            entity.ToTable("forestry_list");

            entity.Property(e => e.Code)
                .ValueGeneratedNever()
                .HasColumnName("code");
            entity.Property(e => e.DbName)
                .HasColumnType("character varying")
                .HasColumnName("db_name");
            entity.Property(e => e.Name)
                .HasColumnType("character varying")
                .HasColumnName("name");
            entity.Property(e => e.Version)
                .HasColumnType("character varying")
                .HasColumnName("version");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
