using DosyaPortali.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace DosyaPortali.Data
{
    public class AppDbContext : IdentityDbContext<AppUser>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<FileItem> FileItems { get; set; }

        public DbSet<Category> Categories { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "Resmi Evraklar" },
                new Category { Id = 2, Name = "Kurulumlar ve Araçlar" },
                new Category { Id = 3, Name = "Medya ve Tasarım Arşivi" },
                new Category { Id = 4, Name = "Raporlar ve Analizler" }
            );
        }
    }
}