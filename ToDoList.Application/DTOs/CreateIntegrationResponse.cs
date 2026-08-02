namespace ToDoList.Application.DTOs
{
    public class CreateIntegrationResponse
    {
        public Guid Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string ApiKey { get; set; } = string.Empty;
    }
}
