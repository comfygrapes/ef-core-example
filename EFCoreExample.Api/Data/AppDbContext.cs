using EFCoreExample.Api.Entities;
using Microsoft.EntityFrameworkCore;

namespace EFCoreExample.Api.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<Todo> Todos { get; set; }
    }
}
