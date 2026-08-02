namespace ToDoList.Application.DTOs
{
    public class CreateIntegrationRequest
    {
        public string Name { get; set; } = string.Empty;

        public DateTime? ExpiresAt { get; set; }
    }
}
