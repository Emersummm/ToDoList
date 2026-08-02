using ToDoList.Domain.Enums;

namespace ToDoList.Domain.Entities
{
    public class ToDo
    {
        public Guid Id { get; set; }
        public string Title { get; set; }
        public string? Description { get; set; }
        public DateTime DueDate { get; set; }
        public EStatusToDo Status { get; set; }
        public EPriorityToDo Priority { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime? UpdatedAt { get; set; }

        protected ToDo() { }
        public ToDo(string title, DateTime dueDate, EPriorityToDo priority, string? description)
        {
            Id = Guid.NewGuid();
            Title = title;
            DueDate = dueDate;
            CreatedAt = DateTime.Now;
            Status = EStatusToDo.Pending;
            Priority = priority;
            Description = description;
        }
    }

}
