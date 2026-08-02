using Azure.Core;
using EFCore.BulkExtensions;
using Microsoft.EntityFrameworkCore;
using ToDoList.Application.DTOs;
using ToDoList.Application.Interfaces;
using ToDoList.Domain.Entities;
using ToDoList.Domain.Enums;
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

        public async Task<PagedResult<ToDo>> GetAllAsync(int page, int pageSize, EStatusToDo? status, EPriorityToDo? priority)
        {
            var query = _context.ToDos.AsNoTracking();

            if (status.HasValue)
            {
                query = query.Where(t => t.Status == status.Value);
            }

            if (priority.HasValue)
            {
                query = query.Where(t => t.Priority == priority.Value);
            }

            var count = await query.CountAsync();

            var items = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();


            return new PagedResult<ToDo> 
            {
                Total = count,
                Items = items,
                PageIndex = page,
                PageSize = pageSize
            };
        }

        public async Task<ToDo?> GetByIdAsync(Guid id)
        {
            return await _context.ToDos
                .AsNoTracking()
                .FirstOrDefaultAsync(x =>  x.Id == id);
        }

        public async Task UpdateAsync(ToDo toDo)
        {
            _context.ToDos.Update(toDo); 

            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(ToDo toDo)
        {
            _context.ToDos.Remove(toDo);

            await _context.SaveChangesAsync();
        }

        public async Task BulkInsertAsync(IEnumerable<ToDo> toDos)
        {
            await _context.BulkInsertAsync(
                toDos.ToList(),
                options =>
                {
                    options.BatchSize = 1000;
                });
        }
    }
}
