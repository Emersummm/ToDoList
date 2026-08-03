using FluentAssertions;
using FluentValidation;
using Microsoft.Extensions.Logging;
using Moq;
using ToDoList.Application.DTOs;
using ToDoList.Application.Interfaces;
using ToDoList.Application.Services;
using ToDoList.Application.Validators;
using ToDoList.Domain.Entities;
using ToDoList.Domain.Enums;
using ToDoList.Domain.Exceptions;
using Xunit;

namespace ToDoList.Tests.Services
{
    public class ToDoServiceTests
    {
        private readonly Mock<IToDoRepository> _repository = new();
        private readonly Mock<IExcelReader> _excelReader = new();

        private readonly IValidator<CreateToDoRequest> _createValidator = new CreateToDoRequestValidator();
        private readonly IValidator<UpdateToDoRequest> _updateValidator = new UpdateToDoRequestValidator();
        private readonly IValidator<FilterToDoRequest> _filterValidator = new FilterToDoRequestValidator();
        private readonly IValidator<ImportToDoRequest> _importValidator = new ImportToDoRequestValidator();
        private readonly IValidator<UpdateToDoStatusRequest> _updateStatusValidator = new UpdateToDoStatusPriorityRequestValidator();
        private readonly Mock<ILogger<ToDoService>> _logger;
        private readonly ToDoService _service;

        public ToDoServiceTests()
        {
            _service = new ToDoService(
                _repository.Object,
                _excelReader.Object,
                _filterValidator,
                _createValidator,
                _updateValidator,
                _importValidator,
                _updateStatusValidator,
                _logger.Object);
        }

        [Fact]
        public async Task CreateToDo_Should_Create_Todo()
        {
            // Arrange
            var request = new CreateToDoRequest
            {
                Title = "Nova tarefa",
                Description = "Descrição",
                DueDate = DateTime.Today.AddDays(5),
                Priority = EPriorityToDo.High
            };

            // Act
            var result = await _service.CreateToDo(request);

            // Assert
            result.Should().NotBeNull();

            result.Title.Should().Be(request.Title);

            _repository.Verify(x =>
                x.AddAsync(It.IsAny<ToDo>()),
                Times.Once);
        }

        [Fact]
        public async Task GetOne_Should_Return_Todo()
        {
            // Arrange
            var todo = new ToDo(
                "Teste",
                DateTime.Today.AddDays(2),
                EPriorityToDo.Medium,
                null);

            _repository
                .Setup(x => x.GetByIdAsync(todo.Id))
                .ReturnsAsync(todo);

            // Act
            var result = await _service.GetOneById(todo.Id);

            // Assert
            result.Should().NotBeNull();
            result.Id.Should().Be(todo.Id);
        }

        [Fact]
        public async Task GetOne_Should_Throw_NotFoundException()
        {
            // Arrange
            _repository
                .Setup(x => x.GetByIdAsync(It.IsAny<Guid>()))
                .ReturnsAsync((ToDo?)null);

            // Act
            Func<Task> act = async () =>
                await _service.GetOneById(Guid.NewGuid());

            // Assert
            await act.Should()
                .ThrowAsync<NotFoundException>();
        }

        [Fact]
        public async Task Delete_Should_Call_Repository()
        {
            // Arrange
            var todo = new ToDo(
                "Teste",
                DateTime.Today.AddDays(2),
                EPriorityToDo.High,
                null);

            _repository
                .Setup(x => x.GetByIdAsync(todo.Id))
                .ReturnsAsync(todo);

            // Act
            await _service.DeleteAsync(todo.Id);

            // Assert
            _repository.Verify(x =>
                x.DeleteAsync(todo.Id),
                Times.Once);
        }

        [Fact]
        public async Task Update_Should_Call_UpdateAsync()
        {
            // Arrange
            var todo = new ToDo(
                "Título",
                DateTime.Today.AddDays(3),
                EPriorityToDo.Low,
                null);

            _repository
                .Setup(x => x.GetByIdAsync(todo.Id))
                .ReturnsAsync(todo);

            var request = new UpdateToDoRequest
            {
                Title = "Novo título",
                Description = "Nova descrição",
                DueDate = DateTime.Today.AddDays(10),
                Status = EStatusToDo.InProgress,
                Priority = EPriorityToDo.High
            };

            // Act
            await _service.UpdateAsync(todo.Id, request);

            // Assert
            _repository.Verify(x =>
                x.UpdateAsync(It.IsAny<ToDo>()),
                Times.Once);
        }

        [Fact]
        public async Task Patch_Should_Update_Status()
        {
            // Arrange
            var todo = new ToDo(
                "Teste",
                DateTime.Today.AddDays(5),
                EPriorityToDo.Low,
                null);

            _repository
                .Setup(x => x.GetByIdAsync(todo.Id))
                .ReturnsAsync(todo);

            var request = new UpdateToDoStatusRequest
            {
                Status = EStatusToDo.Completed
            };

            // Act
            var result = await _service.UpdateStatusAsync(todo.Id, request);

            // Assert
            result.Status.Should().Be(EStatusToDo.Completed);

            _repository.Verify(x =>
                x.UpdateStatusAsync(
                    todo.Id,
                    request.Status,
                    request.Priority),
                Times.Once);
        }

        [Fact]
        public async Task GetAll_Should_Return_PagedResult()
        {
            // Arrange
            _repository
                .Setup(x => x.GetAllAsync(
                    1,
                    10,
                    null,
                    null))
                .ReturnsAsync(new PagedResult<ToDo>
                {
                    Total = 1,
                    PageIndex = 1,
                    PageSize = 10,
                    Items =
                    [
                        new ToDo(
                        "Teste",
                        DateTime.Today.AddDays(2),
                        EPriorityToDo.High,
                        null)
                    ]
                });

            // Act
            var result = await _service.GetAllToDoAsyncy(
                new FilterToDoRequest());

            // Assert
            result.Total.Should().Be(1);
            result.Items.Should().HaveCount(1);
        }
    }
}
