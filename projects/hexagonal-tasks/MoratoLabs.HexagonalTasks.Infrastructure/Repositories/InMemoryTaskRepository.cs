using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using MoratoLabs.HexagonalTasks.Application.Ports;
using MoratoLabs.HexagonalTasks.Domain.Entities;

namespace MoratoLabs.HexagonalTasks.Infrastructure
{
    public class InMemoryTaskRepository : ITaskRepository
    {
        private readonly List<TaskItem> _tasks = new();

        public Task SaveAsync(
            TaskItem task,
            CancellationToken cancellationToken = default)
        {
            _tasks.Add(task);
            return Task.CompletedTask;
        }

        public Task<IReadOnlyList<TaskItem>> GetAllAsync(
            CancellationToken cancellationToken = default)
        {
            IReadOnlyList<TaskItem> tasks = _tasks.AsReadOnly();
            return Task.FromResult(tasks);
        }

        public Task<TaskItem?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var task = _tasks.Find(item => item.Id == id);
            return Task.FromResult(task);
        }
    }
}