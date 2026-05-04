using Microsoft.EntityFrameworkCore;
using ValeAtivos324149349.Models;

namespace ValeAtivos324149349.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Equipamento> Equipamentos { get; set; }
    }
}