namespace ToDoList.Domain.Entities
{
    public class IntegrationClient
    {
        public Guid Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string ApiKeyHash { get; set; } = string.Empty;

        public bool IsActive { get; set; }

        public DateTime? ExpiresAt { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime? LastUsedAt { get; set; }
    }
}
