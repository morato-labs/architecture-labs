using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using System.Linq;
using MoratoLabs.HexagonalTasks.Application.Ports;
using MoratoLabs.HexagonalTasks.Domain.Entities;

namespace MoratoLabs.HexagonalTasks.Infrastructure
{
    public class InMemoryTaskRepository : ITaskRepository
    {
        private readonly List<TaskItem> _tasks = new();

        //public Task SaveAsync(TaskItem task,CancellationToken cancellationToken = default)
        //{
        //    _tasks.Add(task);
        //    return Task.CompletedTask;
        //}

        public Task AddAsync(TaskItem task, CancellationToken cancellationToken = default)
        {
            _tasks.Add(task);
            return Task.CompletedTask;
        }

        public Task SaveChangesAsync(
            CancellationToken cancellationToken = default)
        {
            return Task.CompletedTask;
        }

        public Task<IReadOnlyList<TaskItem>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            IReadOnlyList<TaskItem> tasks = _tasks.AsReadOnly();
            return Task.FromResult(tasks);
        }

        public Task<TaskItem?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var task = _tasks.Find(item => item.Id == id);
            return Task.FromResult(task);
        }

        public Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var task = _tasks.FirstOrDefault(item => item.Id == id);

            if (task is null)
            {
                return Task.FromResult(false);
            }

            _tasks.Remove(task);
            return Task.FromResult(true);
        }
    }
}