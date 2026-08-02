using ToDoList.Application.DTOs;

namespace ToDoList.Application.Interfaces
{
    public interface IExcelReader
    {
        Task<List<ImportToDoRequest>> ReadAsync(Stream stream);
    }
}
