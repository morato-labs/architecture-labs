using System;

namespace MoratoLabs.HexagonalTasks.Domain.Entities
{
    public class TaskItem
    {

        public Guid Id { get; }
        public string Title { get;}
        public bool IsCompleted { get; private set; }
        public DateTimeOffset CreatedAt { get; }



        public TaskItem(string Title)
        {
            if (string.IsNullOrWhiteSpace(Title))
            {
                throw new ArgumentException("O nome é obrigatório", nameof(Title));

            }

            Id = Guid.NewGuid();
            this.Title = Title.Trim();
            IsCompleted = false;
            CreatedAt = DateTimeOffset.UtcNow;
        }

        public void Complete()
        {
            IsCompleted = true;
        }

    }
}
