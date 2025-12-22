using BookAPP.Features.Authors;
using BookAPP.Features.Books;
using CORE.APP.Models;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BookAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthorController : ControllerBase
    {

        private readonly ILogger<AuthorController> _logger;
        private readonly IMediator _mediator;

        public AuthorController(ILogger<AuthorController> logger, IMediator mediator)
        {
            _logger = logger;
            _mediator = mediator;
        }

        [HttpGet]
        [Authorize] // 🔒 Authenticated kullanıcılar
        public async Task<IActionResult> Get(ILogger<AuthorController> logger, IMediator mediator)
        {
            var query = await _mediator.Send(new AuthorQueryRequest());
            var list = await query.ToListAsync();
            return Ok(list);
        }

        [HttpGet("{id}")]
        [Authorize] // 🔒 Authenticated kullanıcılar
        public async Task<IActionResult> Get(int id)
        {
            var query = await _mediator.Send(new AuthorQueryRequest());

            // Asynchronously find the group with the specified ID.
            // If no group matches, item will be null.
            var item = await query.SingleOrDefaultAsync(AuthorResponse => AuthorResponse.Id == id);

            // If the group is not found, return HTTP 404 Not Found.
            if (item is null)
                return NotFound();

            // If the group is found, return it with HTTP 200 OK.
            return Ok(item);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")] // 🔒 Sadece Admin rolü
        public async Task<IActionResult> Post(AuthorCreateRequest request)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    var response = await _mediator.Send(request);
                    if (response.IsSuccessful)
                    {
                        return Ok(response);
                    }
                    ModelState.AddModelError("AUTHORMESSAGE", response.Message);

                }
                return BadRequest(new CommandResponse(false, string.Join("|", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage))));
            }
            catch (Exception ex)
            {
                _logger.LogError("BookPost Exception: " + ex.Message);
                return StatusCode(StatusCodes.Status500InternalServerError, new CommandResponse(false, "An exception occured during Auther Post."));
            }

        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")] // 🔒 Sadece Admin rolü
        public async Task<IActionResult> Delete(int id)
        {
            var response =await _mediator.Send(new AuthorDeleteRequest() { Id=id});
            if(response.IsSuccessful)
                return NoContent();

            return BadRequest(response);
        }

        [HttpPut]
        [Authorize(Roles = "Admin")] // 🔒 Sadece Admin rolü
        public async Task<IActionResult> Put(AuthorUpdateRequest request)
        {
            if (ModelState.IsValid)
            {
                // Send the update request to MediatR, which will route it to the appropriate handler (GroupUpdateHandler).
                var response = await _mediator.Send(request);

                // If the group was updated successfully
                if (response.IsSuccessful)
                {
                    // Way 1: return HTTP 200 OK with the success command response.
                    //return Ok(response);
                    // Way 2: return HTTP 204 No Content (no response body).
                    return NoContent();
                }

                // If the update failed due to business logic (e.g., duplicate title or group not found), return HTTP 400 Bad Request with the command response.
                return BadRequest(response);
            }

            // If the model state is invalid, return HTTP 400 Bad Request with validation error details.
            return BadRequest(ModelState);
        }
    }
}
