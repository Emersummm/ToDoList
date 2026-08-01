using Microsoft.AspNetCore.Mvc;
using ToDoList.Application.DTOs;
using ToDoList.Application.Interfaces;

namespace ToDoList.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ToDoController : ControllerBase
    {
        private readonly IToDoService _toDoService;


        public ToDoController(IToDoService toDoService)
        {
            _toDoService = toDoService;
        }

        [HttpPost("")]
        public async Task<IActionResult> CreateToDo(CreateToDoRequest request)
        {
            var todo = await _toDoService.CreateToDo(request);

            return CreatedAtAction(nameof(ListToDo), new { id = todo.Id }, todo);
        }

        [HttpGet("")]
        public async Task<IActionResult> ListToDo([FromQuery] FilterToDoRequest request)
        {
            return Ok(await _toDoService.GetAllToDoAsyncy(request));
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetOne(Guid id)
        {
            return Ok(await _toDoService.GetOneById(id));
        }

        [HttpPut("{id:guid}")]
        public async Task<ActionResult<ToDoDetails>> Update(Guid id, UpdateToDoRequest request)
        {
            var todo = await _toDoService.UpdateAsync(id, request);

            return Ok(todo);
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            await _toDoService.DeleteAsync(id);

            return NoContent();
        }
    }
}
