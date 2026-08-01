using Microsoft.EntityFrameworkCore;
using ToDoList.Application.Interfaces;
using ToDoList.Domain.Entities;
using ToDoList.Infrastructure.Context;

namespace ToDoList.Infrastructure.Repositories
{
    public class ToDoRepository : IToDoRepository
    {
        private readonly SqlServerContext _context;

        public ToDoRepository(SqlServerContext context)
        {
            _context = context;
        }

        public async Task AddAsync(ToDo toDo)
        {
            await _context.ToDos.AddAsync(toDo);
            await _context.SaveChangesAsync();
        }

        public Task<List<ToDo>> GetAllAsync()
        {
            return _context.ToDos.ToListAsync();
        }
    }
}
