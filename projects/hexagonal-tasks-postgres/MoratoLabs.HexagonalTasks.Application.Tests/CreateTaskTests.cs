using MoratoLabs.HexagonalTasks.Application.Ports;
using MoratoLabs.HexagonalTasks.Application.UseCases;
using MoratoLabs.HexagonalTasks.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MoratoLabs.HexagonalTasks.Application.Tests
{
    public class CreateTaskTests
    {

        [Fact]
        public async Task ExecuteAsync_WithValidTitle_SavesAndReturnsTask()
        {
            var repository = new FakeTaskRepository();
            var useCase = new CreateTask(repository);

            var title = "Estudar C#";
            var result = await useCase.ExecuteAsync(title);
            
            

            Assert.Equal(title, result.Title);
            Assert.Same(result, repository.SavedTask);
        }
        private class FakeTaskRepository : ITaskRepository
        {
            public TaskItem? SavedTask { get; private set; }


            // Código auxiliar dos testes
            //public Task SaveAsync(TaskItem task, CancellationToken cancellationToken = default)
            //{
            //    SavedTask = task;
            //    return Task.CompletedTask;
            //}

            public Task AddAsync(TaskItem task, CancellationToken cancellationToken = default)
            {
                // Mantenha aqui o comportamento que o fake já tinha para SaveAsync.
                SavedTask = task;
                return Task.CompletedTask;

            }

            public Task SaveChangesAsync(
                CancellationToken cancellationToken = default)
            {
                return Task.CompletedTask;
            }

            public Task<IReadOnlyList<TaskItem>> GetAllAsync(CancellationToken cancellationToken = default)
            {
                return Task.FromResult<IReadOnlyList<TaskItem>>(
                    Array.Empty<TaskItem>());
            }

            public Task<TaskItem?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
            {
                TaskItem? task = SavedTask?.Id == id ? SavedTask : null;
                return Task.FromResult(task);
            }

            public Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
            {
                return Task.FromResult(false);
            }
        }
    }
}
