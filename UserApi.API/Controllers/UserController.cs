using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Threading;
using UserApi.Application.Commands;
using UserApi.Application.Queries;

namespace UserApi.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        private readonly IMediator _mediator;
        public UserController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        public async Task<IActionResult> CreateUser([FromBody] CreateUserCommand command)
        {
            var userId = await _mediator.Send(command);
            return Ok(new { id = userId });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUser(int id)
        {
            var result = await _mediator.Send(new DeleteUserCommand { Id = id });
            if (!result)
                return NotFound();
            return NoContent();
        }

        [HttpGet] 
        public async Task<IActionResult> GetAllUser(CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new GetAllUsersQuery(), cancellationToken);
            return Ok(result);
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateUser(int id, [FromBody] UpdateUserCommand command)
        {
            if (id != command.Id)
                return BadRequest("ID uyuşmuyor.");

            var result = await _mediator.Send(command);
            if (!result)
                return NotFound();

            return NoContent();
        }

    }
}
