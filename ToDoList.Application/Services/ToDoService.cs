using ToDoList.Application.DTOs;
using ToDoList.Application.Interfaces;
using ToDoList.Domain.Entities;

namespace ToDoList.Application.Services
{
    public class ToDoService : IToDoService
    {
        private readonly IToDoRepository _repository;

        public ToDoService(IToDoRepository repository)
        {
            _repository = repository;
        }

        public async Task<ToDoResponse> CreateToDo(CreateToDoRequest request)
        {
            if (request.DueDate < DateTime.Now)
                throw new ArgumentException("Data de vencimento deve ser maior que hoje");

            var todo = new ToDo(request.Title, request.DueDate, request.Priority, request.Description);

            await _repository.AddAsync(todo);

            return new ToDoResponse(
                todo.Id, todo.Title, todo.Description, todo.DueDate, todo.Status, todo.Priority
            );
        }

        public async Task<List<ToDoResponse>> GetAllToDoAsyncy()
        {
            var users = await _repository.GetAllAsync();

            return users.Select(todo =>
                new ToDoResponse(todo.Id, todo.Title, todo.Description, todo.DueDate, todo.Status, todo.Priority))
                .ToList();
        }
    }
}
