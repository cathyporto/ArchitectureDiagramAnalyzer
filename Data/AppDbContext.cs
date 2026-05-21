using ArchitectureDiagramAnalyzer.Models;
using Microsoft.EntityFrameworkCore;

namespace ArchitectureDiagramAnalyzer.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<DiagramAnalysis> DiagramAnalyses => Set<DiagramAnalysis>();
}
