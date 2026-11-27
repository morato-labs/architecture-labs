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
    public class ListTasksTests
    {

        private class FakeTaskRepository : ITaskRepository
        {
            private readonly IReadOnlyList<TaskItem> _tasks;

            public FakeTaskRepository(TaskItem task)
            {
                _tasks = new List<TaskItem> { task };
            }

            //public Task SaveAsync(
            //    TaskItem task,
            //    CancellationToken cancellationToken = default)
            //{
            //    return Task.CompletedTask;
            //}

            public Task AddAsync(TaskItem task, CancellationToken cancellationToken = default)
            {
                // Mantenha aqui o comportamento que o fake já tinha para SaveAsync.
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
                return Task.FromResult(_tasks);
            }

            public Task<TaskItem?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
            {
                var task = _tasks.FirstOrDefault(item => item.Id == id);
                return Task.FromResult(task);
            }

            public Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
            {
                return Task.FromResult(false);
            }
        }

        [Fact]
        public async Task ExecuteAsync_ReturnsTasksFromRepository()
        {
            var expectedTask = new TaskItem("Estudar testes");
            var repository = new FakeTaskRepository(expectedTask);
            var useCase = new ListTasks(repository);

            var result = await useCase.ExecuteAsync();

            Assert.Single(result);
            Assert.Same(expectedTask, result[0]);

        }



        
    }
}
