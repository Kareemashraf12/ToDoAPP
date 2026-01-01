using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using ToDoApp.Domain.Entities;
using ToDoApp.Infrastructure.Identity;

namespace ToDoApp.Infrastructure.Data
{
    public class AppDbContext : IdentityDbContext<ApplicationUser>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        // DbSet for ToDo items
        public DbSet<ToDoItem> ToDoItems => Set<ToDoItem>();

        // Optional: Configure entity mappings if needed
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Example: Configure CreatedAt to have default value
            modelBuilder.Entity<ToDoItem>()
                .Property(t => t.CreatedAt)
                .HasDefaultValueSql("GETDATE()");

            // Example: Ensure Title is required
            modelBuilder.Entity<ToDoItem>()
                .Property(t => t.Title)
                .IsRequired();
        }
    }
}
