using ToDoList.Application.DTOs;
using ToDoList.Application.Interfaces;
using ToDoList.Domain.Entities;
using ToDoList.Domain.Exceptions;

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

            return new ToDoResponse {
                Id = todo.Id,
                Title = todo.Title,
                Description = todo.Description,
                DueDate = todo.DueDate,
                Status = todo.Status,
                Priority = todo.Priority
            };
        }

        public async Task<PagedResult<ToDoResponse>> GetAllToDoAsyncy(FilterToDoRequest request)
        {
            var result = await _repository.GetAllAsync(request.Page, request.PageSize, request.Status, request.Priority);

            return new PagedResult<ToDoResponse>
            {
                Total = result.Total,
                Items = result.Items.Select(t => new ToDoResponse
                {
                    Id = t.Id,
                    Title = t.Title,
                    Description = t.Description,
                    DueDate = t.DueDate,
                    Status = t.Status,
                    Priority = t.Priority
                })
            };
        }

        public async Task<ToDoDetails> GetOneById(Guid id)
        {
            var result = await _repository.GetByIdAsync(id) ?? throw new NotFoundException("Tarefa não encontrada!");

            return new ToDoDetails
            {
                Id = result.Id,
                Title = result.Title,
                Description = result.Description,
                DueDate = result.DueDate,
                Status = result.Status,
                Priority = result.Priority,
                CreatedAt = result.CreatedAt,
                UpdatedAt = result.UpdatedAt
            };
        }
    }
}
