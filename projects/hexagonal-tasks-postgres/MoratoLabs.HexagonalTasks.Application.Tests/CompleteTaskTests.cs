using MoratoLabs.HexagonalTasks.Application.Ports;
using MoratoLabs.HexagonalTasks.Application.UseCases;
using MoratoLabs.HexagonalTasks.Domain.Entities;

namespace MoratoLabs.HexagonalTasks.Application.Tests
{
    public class CompleteTaskTests
    {
        [Fact]
        public async Task ExecuteAsync_WhenTaskExists_CompletesAndReturnsTask()
        {
            var task = new TaskItem("Estudar C#");
            var repository = new FakeTaskRepository(task);
            var useCase = new CompleteTask(repository);

            var result = await useCase.ExecuteAsync(task.Id);

            Assert.Same(task, result);
            Assert.True(result!.IsCompleted);
            Assert.True(repository.SaveCalled);


        }

        [Fact]
        public async Task ExecuteAsync_WhenTaskDoesNotExist_ReturnsNull()
        {
            var repository = new FakeTaskRepository();
            var useCase = new CompleteTask(repository);

            var result = await useCase.ExecuteAsync(Guid.NewGuid());

            Assert.Null(result);
           
        }

        private class FakeTaskRepository : ITaskRepository
        {
            private readonly TaskItem? _task;
            public bool SaveCalled { get; private set; }

            public FakeTaskRepository(TaskItem? task = null)
            {
                _task = task;
            }

            //public Task SaveAsync(
            //    TaskItem task,
            //    CancellationToken cancellationToken = default)
            //{
            //    SaveCalled = true;
            //    return Task.CompletedTask;
            //}

            public Task AddAsync(TaskItem task,CancellationToken cancellationToken = default)
            {
                // Mantenha aqui o comportamento que o fake já tinha para SaveAsync.
                return Task.CompletedTask;
            }

            public Task SaveChangesAsync(CancellationToken cancellationToken = default)
            {
                SaveCalled = true;
                return Task.CompletedTask;
            }

            public Task<IReadOnlyList<TaskItem>> GetAllAsync(
                CancellationToken cancellationToken = default)
            {
                IReadOnlyList<TaskItem> tasks =
                    _task is null ? Array.Empty<TaskItem>() : new[] { _task };

                return Task.FromResult(tasks);
            }

            public Task<TaskItem?> GetByIdAsync(
                Guid id,
                CancellationToken cancellationToken = default)
            {
                TaskItem? result = _task?.Id == id ? _task : null;
                return Task.FromResult(result);
            }

            public Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
            {
                return Task.FromResult(false);
            }
        }
    }
}