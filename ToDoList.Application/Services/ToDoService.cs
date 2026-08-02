using Microsoft.AspNetCore.Http;
using ToDoList.Application.DTOs;
using ToDoList.Application.Interfaces;
using ToDoList.Domain.Entities;
using ToDoList.Domain.Enums;
using ToDoList.Domain.Exceptions;

namespace ToDoList.Application.Services
{
    public class ToDoService : IToDoService
    {
        private readonly IToDoRepository _repository;
        private readonly IExcelReader excelReader;

        public ToDoService(IToDoRepository repository, IExcelReader excelReader)
        {
            _repository = repository;
            this.excelReader = excelReader;
        }

        public async Task<ToDoResponse> CreateToDo(CreateToDoRequest request)
        {
            if (request.DueDate.Date <= DateTime.Now.Date)
                throw new ArgumentException("A data de vencimento deve ser pelo menos um dia maior que atual");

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

            return result.Map(t => new ToDoResponse
            {
                Id = t.Id,
                Title = t.Title,
                Description = t.Description,
                DueDate = t.DueDate,
                Status = t.Status,
                Priority = t.Priority
            });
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

        public async Task<ToDoDetails> UpdateAsync(Guid id, UpdateToDoRequest request)
        {
            var todo = await _repository.GetByIdAsync(id) ?? throw new NotFoundException("Tarefa não encontrada.");

            if (request.DueDate.Date <= DateTime.Now.Date)
                throw new ArgumentException("A data de vencimento deve ser pelo menos um dia maior que atual");

            todo.Title = request.Title;
            todo.Description = request.Description;
            todo.DueDate = request.DueDate;
            todo.Status = request.Status;
            todo.Priority = request.Priority;
            todo.UpdatedAt = DateTime.Now;

            await _repository.UpdateAsync(todo);

            return new ToDoDetails
            {
                Id = todo.Id,
                Title = todo.Title,
                Description = todo.Description,
                DueDate = todo.DueDate,
                Status = todo.Status,
                Priority = todo.Priority,
                UpdatedAt= todo.UpdatedAt,
                CreatedAt= todo.CreatedAt
            };
        }

        public async Task DeleteAsync(Guid id)
        {
            var todo = await _repository.GetByIdAsync(id);

            if (todo is null)
                throw new NotFoundException("Tarefa não encontrada.");

            await _repository.DeleteAsync(todo);
        }

        public async Task<ImportToDoResult> ImportToDoExcel(IFormFile file)
        {
            using var stream = file.OpenReadStream();

            var rows = await excelReader.ReadAsync(stream);

            var response = new ImportToDoResult
            {
                TotalRows = rows.Count
            };

            var validTodos = new List<ToDo>();

            foreach (var row in rows)
            {
                if (string.IsNullOrWhiteSpace(row.Title))
                {
                    response.Errors.Add(new ImportError
                    {
                        Row = row.RowNumber,
                        Message = "Título obrigatório."
                    });

                    continue;
                }

                if (row.DueDate.Date <= DateTime.Today)
                {
                    response.Errors.Add(new ImportError
                    {
                        Row = row.RowNumber,
                        Message = "Data deve ser futura."
                    });

                    continue;
                }

                validTodos.Add(new ToDo
                (
                    row.Title,
                    row.DueDate,
                    row.Priority,
                    row.Description
                ));
            }

            if (validTodos.Any())
            {
                await _repository.BulkInsertAsync(validTodos);
            }

            response.Imported = validTodos.Count;
            response.Failed = response.Errors.Count;

            return response;
        }

    }
}
