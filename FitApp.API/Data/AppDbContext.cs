using FitApp.Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace FitApp.API.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
        
    }
    public DbSet<Exercise> Exercises { get; set; }
}