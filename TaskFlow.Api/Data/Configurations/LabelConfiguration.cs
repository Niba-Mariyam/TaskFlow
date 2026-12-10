using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TaskFlow.Api.Entities;

namespace TaskFlow.Api.Data.Configurations
{
    public class LabelConfiguration : IEntityTypeConfiguration<Label>
    {
        public void Configure(EntityTypeBuilder<Label> builder)
        {
            builder.Property(l => l.Name).IsRequired().HasMaxLength(50);
            builder.HasIndex(l => l.Name).IsUnique();

            builder.HasMany(l => l.TaskItems)
                    .WithMany(t => t.Labels)
                    .UsingEntity(j => j.ToTable("TaskItemLabels"));
            builder.ToTable(t => t.HasCheckConstraint("CK_Labels_Name_NotEmpty", "[Name] <> ''"));
        }
    }
}
