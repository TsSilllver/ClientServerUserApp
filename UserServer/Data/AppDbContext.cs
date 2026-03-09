using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Reflection.Emit;
using UserServer.Models;

namespace UserServer.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<User> Users { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // База данных будет создана в папке проекта с именем users.db
            optionsBuilder.UseSqlite("Data Source=users.db");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Можно задать дополнительные настройки, например, индексы
            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique(); // чтобы не было дублей email
        }
    }
}