using MoratoLabs.HexagonalTasks.Application.Ports;
using MoratoLabs.HexagonalTasks.Application.UseCases;
using MoratoLabs.HexagonalTasks.Domain.Entities;

namespace MoratoLabs.HexagonalTasks.Application.Tests
{
    public class DeleteTaskTests
    {
        [Fact]
        public async Task ExecuteAsync_WhenTaskExists_DeletesAndReturnsTrue()
        {
            var task = new TaskItem("Estudar C#");
            var repository = new FakeTaskRepository(task);
            var useCase = new DeleteTask(repository);

            var result = await useCase.ExecuteAsync(task.Id);

            Assert.True(result);
            Assert.Null(await repository.GetByIdAsync(task.Id));
        }

        [Fact]
        public async Task ExecuteAsync_WhenTaskDoesNotExist_ReturnsFalse()
        {
            var repository = new FakeTaskRepository();
            var useCase = new DeleteTask(repository);

            var result = await useCase.ExecuteAsync(Guid.NewGuid());

            Assert.False(result);
        }

        private sealed class FakeTaskRepository : ITaskRepository
        {
            private readonly List<TaskItem> _tasks = new();

            public FakeTaskRepository(TaskItem? task = null)
            {
                if (task is not null)
                {
                    _tasks.Add(task);
                }
            }

            //public Task SaveAsync(
            //    TaskItem task,
            //    CancellationToken cancellationToken = default)
            //{
            //    _tasks.Add(task);
            //    return Task.CompletedTask;
            //}

            public Task AddAsync(TaskItem task, CancellationToken cancellationToken = default)
            {
                // Mantenha aqui o comportamento que o fake já tinha para SaveAsync.
                _tasks.Add(task);
                return Task.CompletedTask;
            }

            public Task SaveChangesAsync(
                CancellationToken cancellationToken = default)
            {
                return Task.CompletedTask;
            }

            public Task<IReadOnlyList<TaskItem>> GetAllAsync(
                CancellationToken cancellationToken = default)
            {
                return Task.FromResult<IReadOnlyList<TaskItem>>(_tasks.AsReadOnly());
            }

            public Task<TaskItem?> GetByIdAsync(
                Guid id,
                CancellationToken cancellationToken = default)
            {
                return Task.FromResult(_tasks.FirstOrDefault(item => item.Id == id));
            }

            public Task<bool> DeleteAsync(
                Guid id,
                CancellationToken cancellationToken = default)
            {
                var task = _tasks.FirstOrDefault(item => item.Id == id);
                return Task.FromResult(task is not null && _tasks.Remove(task));
            }
        }
    }
}
