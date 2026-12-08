using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TaskFlow.Api.Entities;

namespace TaskFlow.Api.Data.Configurations
{

    public class ProjectConfiguration : IEntityTypeConfiguration<Project>
    {
        public void Configure(EntityTypeBuilder<Project> builder)
        {
            builder.Property(p => p.ProjectName).IsRequired().HasMaxLength(100);
            builder.HasIndex(p => p.ProjectName);

            builder.HasMany(p=>p.TaskItems)
                   .WithOne(t=>t.Project)
                   .HasForeignKey(t=>t.ProjectId)
                   .OnDelete(DeleteBehavior.Cascade);
            builder.HasData(
                new Project
                {
                    ProjectId = 9999,
                    ProjectName = "Sample Project(seeded)",
                    Description = "Inserted by a migration",
                    CreatedAt = new DateTime(2026, 1, 1)
                });
        }
    }
}
