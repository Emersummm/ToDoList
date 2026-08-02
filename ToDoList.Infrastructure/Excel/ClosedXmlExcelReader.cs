using ClosedXML.Excel;
using ToDoList.Application.DTOs;
using ToDoList.Application.Interfaces;
using ToDoList.Domain.Enums;

namespace ToDoList.Infrastructure.Excel
{
    public class ClosedXmlExcelReader : IExcelReader
    {
        public Task<List<ImportToDoRequest>> ReadAsync(Stream stream)
        {
            using var workbook = new XLWorkbook(stream);

            var worksheet = workbook.Worksheet(1);

            var rows = new List<ImportToDoRequest>();

            foreach (var row in worksheet.RowsUsed().Skip(1))
            {
                rows.Add(new ImportToDoRequest
                {
                    RowNumber = row.RowNumber(),
                    Title = row.Cell(1).GetString(),
                    Description = row.Cell(2).GetString(),
                    DueDate = row.Cell(3).GetDateTime(),
                    Priority = Enum.Parse<EPriorityToDo>(row.Cell(4).GetString(), true)
                });
            }

            return Task.FromResult(rows);
        }
    }
}
