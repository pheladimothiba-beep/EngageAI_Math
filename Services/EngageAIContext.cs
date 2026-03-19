using EngageAI_Math.Models;
using Microsoft.EntityFrameworkCore;
using System.IO;

public class EngageAIContext : DbContext
{
    public DbSet<LearnerConcept> Concepts { get; set; } = null!;
    public DbSet<UserProgress> Progress { get; set; } = null!;

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        var dbPath = Path.Combine(FileSystem.AppDataDirectory, "EngageAI.db3");
        optionsBuilder.UseSqlite($"Filename={dbPath}");
    }
}