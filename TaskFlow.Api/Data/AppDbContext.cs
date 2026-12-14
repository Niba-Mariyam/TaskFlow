using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using TaskFlow.Api.Entities;

namespace TaskFlow.Api.Data
{
    public class AppDbContext : IdentityDbContext<AppUser, IdentityRole<int>, int>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Project> Projects => Set<Project>();
        public DbSet<TaskItem> TaskItems => Set<TaskItem>();
        public DbSet<Comment> Comments=> Set<Comment>();
        public DbSet<Label> Labels => Set<Label>();
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            //moved to Fluent API
            //modelBuilder.Entity<TaskItem>().HasQueryFilter(t => !t.IsDeleted);
            //modelBuilder.Entity<Comment>().HasQueryFilter(c=>!c.TaskItem.IsDeleted);
            //modelBuilder.Entity<Project>().HasData(
            //    new Project
            //    {
            //        ProjectId = 9999,
            //        ProjectName = "Sample Project(seeded)",
            //        Description = "Inserted by a migration",
            //        CreatedAt = new DateTime(2026, 1, 1)
            //    });

            modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);

        }
    }
}
