using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ToDoList.Application.DTOs;
using ToDoList.Application.Interfaces;

namespace ToDoList.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ToDosController : ControllerBase
    {
        private readonly IToDoService _toDoService;


        public ToDosController(IToDoService toDoService)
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

        [HttpPatch("{id:guid}/status")]
        public async Task<ActionResult<ToDoDetails>> PatchStatus(Guid id, [FromBody] UpdateToDoStatusRequest request)
        {
            var toDo = await _toDoService.UpdateStatusAsync(id, request);

            return Ok(toDo);
        }

        [HttpPost("import")]
        public async Task<ActionResult<ImportToDoResult>> Import(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest("Arquivo inválido.");

            if (!Path.GetExtension(file.FileName).Equals(".xlsx", StringComparison.OrdinalIgnoreCase))
                return BadRequest("Somente arquivos .xlsx.");

            var result = await _toDoService.ImportToDoExcel(file);

            return Ok(result);
        }
    }
}
