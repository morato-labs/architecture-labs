using System;

namespace MoratoLabs.HexagonalTasks.Domain.Entities
{
    public class TaskItem
    {

        public Guid Id { get; }
        public string Title { get; set; }
        public bool IsComplete { get; private set; }
        public DateTimeOffset CreatAt { get; }



        public TaskItem(string Title)
        {
            if (string.IsNullOrWhiteSpace(Title))
            {
                throw new ArgumentNullException("O nome é obrigatório", nameof(Title));

                Id = Guid.NewGuid();
                Title = Title.Trim();
                IsComplete = false;
                CreatAt = DateTimeOffset.UtcNow;


            }
        }

        public void Complete()
        {
            IsComplete = true;
        }

    }
}
