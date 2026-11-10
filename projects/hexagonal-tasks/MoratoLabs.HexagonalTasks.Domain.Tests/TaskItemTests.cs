using System;
using System.Runtime.InteropServices.ObjectiveC;
using MoratoLabs.HexagonalTasks.Domain.Entities;

namespace MoratoLabs.HexagonalTasks.Domain.Tests
{

    public class TaskItemTests()
    {
        [Fact]
        public void Constructor_WithValidTitle_CreatesTask()
        {
            var task = new TaskItem("  Estudar C#  ");
            Assert.NotEqual(Guid.Empty, task.Id);
            Assert.Equal("Estudar C#", task.Title);
            Assert.False(task.IsCompleted);
            Assert.NotEqual(default, task.CreatedAt);
        }

        [Fact]
        public void Complete_SetsIsCompletedToTrue()
        {
            var task = new TaskItem("Estudar C#");

            task.Complete();

            Assert.True(task.IsCompleted);
        }

        [Fact]
        public void Constructor_WithNullTitle_ThrowsArgumentException()
        {
            Assert.Throws<ArgumentException>(() => new TaskItem(null!));
        }

        [Theory]
        [InlineData("")]
        [InlineData("   ")]
        public void Constructor_WithEmptyOrWhitespaceTitle_ThrowsArgumentException(string title)
        {
            Assert.Throws<ArgumentException>(() => new TaskItem(title));
        }

    }
}
