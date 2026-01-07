using Microsoft.EntityFrameworkCore;
using FileManagement.Model;

namespace FileManagement.Data
{
    public class AppDbContext : DbContext

    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        public DbSet<Student> Studentss { get; set; }
    }
}

