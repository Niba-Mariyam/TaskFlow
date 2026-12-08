using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TaskFlow.Api.Entities;

namespace TaskFlow.Api.Data.Configurations
{
    public class TaskItemConfiguration : IEntityTypeConfiguration<TaskItem>
    {
        public void Configure(EntityTypeBuilder<TaskItem> builder)
        {
            builder.Property(t => t.TaskName).IsRequired().HasMaxLength(200);
            builder.Property(t => t.RowVersion).IsRowVersion();
            builder.HasIndex(t => new { t.ProjectId, t.Status });

            builder.HasMany(t=>t.Comments)
                   .WithOne(c=>c.TaskItem)
                   .HasForeignKey(c=>c.TaskItemId)
                   .OnDelete(DeleteBehavior.Cascade);
            builder.HasQueryFilter(t => !t.IsDeleted);
        }
    }
}
