using Microsoft.EntityFrameworkCore;
using TodoApi.Models;

namespace csharp_refresh_project.Data
{
    public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
    {
        public DbSet<TodoItem> TodoItems { get; set; } = null!;
    }
}