using Microsoft.EntityFrameworkCore;
using PrincipalEngineer.Analysis.Core.Entities;

namespace PrincipalEngineer.Analysis.Infrastructure.Persistence;

public class AnalysisDbContext : DbContext
{
    public AnalysisDbContext(DbContextOptions<AnalysisDbContext> options) : base(options)
    {
    }

    public DbSet<Project> Projects => Set<Project>();
    public DbSet<AnalysisRun> Analyses => Set<AnalysisRun>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Project>(entity =>
        {
            entity.ToTable("projects");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Name).IsRequired().HasMaxLength(200);
            entity.Property(x => x.RepositoryUrl).HasMaxLength(500);
            entity.Property(x => x.CreatedAtUtc).IsRequired();
        });

        modelBuilder.Entity<AnalysisRun>(entity =>
        {
            entity.ToTable("analyses");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.ProjectId).IsRequired();
            entity.Property(x => x.Status).IsRequired();
            entity.Property(x => x.CreatedAtUtc).IsRequired();
            entity.HasIndex(x => x.ProjectId);
        });
    }
}
