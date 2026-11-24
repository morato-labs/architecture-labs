using Microsoft.EntityFrameworkCore;
using MoratoLabs.HexagonalTasks.Domain.Entities;

namespace MoratoLabs.HexagonalTasks.Infrastructure.Persistence
{
    public class TasksDbContext: DbContext
    {
        public TasksDbContext(DbContextOptions<TasksDbContext> options) : base(options)
        {

        }

        public DbSet<TaskItem> Tasks => Set<TaskItem>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfiguration(new TaskItemConfiguration());
        }
    }
}