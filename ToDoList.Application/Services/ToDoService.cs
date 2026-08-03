using FluentValidation;
using Microsoft.AspNetCore.Http;
using ToDoList.Application.DTOs;
using ToDoList.Application.Interfaces;
using ToDoList.Application.Validators;
using ToDoList.Domain.Entities;
using ToDoList.Domain.Exceptions;

namespace ToDoList.Application.Services
{
    public class ToDoService : IToDoService
    {
        private readonly IToDoRepository _repository;
        private readonly IExcelReader excelReader;
        private readonly IValidator<FilterToDoRequest> _filterValidator;
        private readonly IValidator<CreateToDoRequest> _createValidator;
        private readonly IValidator<UpdateToDoRequest> _updateValidator;
        private readonly IValidator<ImportToDoRequest> _importValidator;
        private readonly IValidator<UpdateToDoStatusRequest> _updateStatusValidator;


        public ToDoService(IToDoRepository repository,
            IExcelReader excelReader,
            IValidator<FilterToDoRequest> filterValidator,
            IValidator<CreateToDoRequest> createValidator,
            IValidator<UpdateToDoRequest> updateValidator,
            IValidator<ImportToDoRequest> importValidator,
            IValidator<UpdateToDoStatusRequest> updateStatusValidator)
        {
            _repository = repository;
            this.excelReader = excelReader;
            _filterValidator = filterValidator;
            _createValidator = createValidator;
            _updateValidator = updateValidator;
            _importValidator = importValidator;
            _updateStatusValidator = updateStatusValidator;
        }

        public async Task<ToDoResponse> CreateToDo(CreateToDoRequest request)
        {

            await _createValidator.ValidateAndThrowAsync(request);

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
            await _filterValidator.ValidateAndThrowAsync(request);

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

            await _updateValidator.ValidateAndThrowAsync(request);

            var todo = await _repository.GetByIdAsync(id) ?? throw new NotFoundException("Tarefa não encontrada.");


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

            await _repository.DeleteAsync(id);
        }

        public async Task<ToDoDetails> UpdateStatusAsync(Guid id, UpdateToDoStatusRequest request)
        {
            await _updateStatusValidator.ValidateAndThrowAsync(request);

            var todo = await _repository.GetByIdAsync(id);

            if (todo is null)
                throw new NotFoundException("Tarefa não encontrada.");

            await _repository.UpdateStatusAsync(
                id,
                request.Status,
                request.Priority);

            if (request.Status.HasValue)
                todo.Status = request.Status.Value;

            if (request.Priority.HasValue)
                todo.Priority = request.Priority.Value;


            return new ToDoDetails
            {
                Id = todo.Id,
                Title = todo.Title,
                DueDate = todo.DueDate,
                Status = todo.Status,
                Priority = todo.Priority,
                UpdatedAt = todo.UpdatedAt,
                CreatedAt = todo.CreatedAt
            };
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
                var validation = await _importValidator.ValidateAsync(row);

                if (!validation.IsValid)
                {
                    foreach (var error in validation.Errors)
                    {
                        response.Errors.Add(new ImportError
                        {
                            Row = row.RowNumber,
                            Message = error.ErrorMessage
                        });
                    }

                    continue;
                }

                validTodos.Add(new ToDo(
                    row.Title,
                    row.DueDate,
                    row.Priority,
                    row.Description));
            }

            if (validTodos.Count > 0)
            {
                await _repository.BulkInsertAsync(validTodos);
            }

            response.Imported = validTodos.Count;
            response.Failed = response.Errors.Count;

            return response;
        }

    }
}
