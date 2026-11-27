using Microsoft.EntityFrameworkCore;
using MoratoLabs.HexagonalTasks.Application.Ports;
using MoratoLabs.HexagonalTasks.Domain.Entities;
using MoratoLabs.HexagonalTasks.Infrastructure.Persistence;

namespace MoratoLabs.HexagonalTasks.Infrastructure.Repositories
{
 public class PostgresTaskRepository: ITaskRepository
    {
        private readonly TasksDbContext _dbContext;

        public PostgresTaskRepository(TasksDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task AddAsync(TaskItem task, CancellationToken cancellationToken = default)
        {
            await _dbContext.Tasks.AddAsync(task, cancellationToken);
        }

        public Task SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            return _dbContext.SaveChangesAsync(cancellationToken);
        }

        public async Task<IReadOnlyList<TaskItem>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            return await _dbContext.Tasks
                .AsNoTracking()
                .ToListAsync(cancellationToken);
        }

        public Task<TaskItem?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return _dbContext.Tasks
                .FirstOrDefaultAsync(task => task.Id == id, cancellationToken);
        }
        public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var task = await GetByIdAsync(id, cancellationToken);

            if (task is null)
            {
                return false;
            }

            _dbContext.Tasks.Remove(task);
            await SaveChangesAsync(cancellationToken);

            return true;
        }


    }
}
