using Microsoft.EntityFrameworkCore;
using TodoApp.Mvc.Models;

namespace TodoApp.Mvc.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<TaskItem> Tasks { get; set; } = null!;
}
