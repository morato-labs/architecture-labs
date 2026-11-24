using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MoratoLabs.HexagonalTasks.Domain.Entities;

namespace MoratoLabs.HexagonalTasks.Infrastructure.Persistence
{
   public class TaskItemConfiguration : IEntityTypeConfiguration<TaskItem>
    {
        public void Configure(EntityTypeBuilder<TaskItem> builder)
        {
            builder.ToTable("tasks");
            builder.HasKey(task => task.Id);
            builder.Property(task => task.Id)
                .ValueGeneratedNever();
            builder.Property(task => task.Title)
                .IsRequired()
                .HasMaxLength(200);
            builder.Property(task => task.IsCompleted)
                .IsRequired();
            builder.Property(task => task.CreatedAt)
                .IsRequired();
        }
    }
}
