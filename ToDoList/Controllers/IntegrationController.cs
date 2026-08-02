using Microsoft.AspNetCore.Mvc;
using ToDoList.Application.DTOs;
using ToDoList.Application.Interfaces;

namespace ToDoList.Controllers
{
    [ApiController]
    [Route("api/integrations")]
    public class IntegrationController : ControllerBase
    {
        private readonly IIntegrationService _service;

        public IntegrationController(IIntegrationService service)
        {
            _service = service;
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateIntegrationRequest request)
        {
            var response = await _service.CreateAsync(request);

            return CreatedAtAction(
                nameof(GetById),
                new { id = response.Id },
                response);
        }

        [HttpGet("{id:guid}")]
        public IActionResult GetById(Guid id)
        {
            return Ok();
        }
    }
}
