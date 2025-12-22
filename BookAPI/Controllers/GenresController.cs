using BookAPP.Features.Books;
using BookAPP.Features.Genres;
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
    public class GenresController : ControllerBase
    {
        private readonly ILogger<GenresController> _logger;
        private readonly IMediator _mediator;

        public GenresController(ILogger<GenresController> logger, IMediator mediator)
        {
            _logger = logger;
            _mediator = mediator;
        }

        [HttpGet]
        [Authorize] // 🔒 Authenticated kullanıcılar
        public async Task<IActionResult> Get()
        {
            var query = await _mediator.Send(new GenreQueryRequest());
            var list = await query.ToListAsync();
            return Ok(list);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")] // 🔒 Sadece Admin rolü
        public async Task<IActionResult> Post(GenreCreateRequest request)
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

                    ModelState.AddModelError("GENREPOST", response.Message);
                }
                return BadRequest(new CommandResponse(false, string.Join("|", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage))));

            }
            catch (Exception ex)
            {
                _logger.LogError("BookPost Exception: " + ex.Message);
                return StatusCode(StatusCodes.Status500InternalServerError, new CommandResponse(false, "An exception occured during GenrePost."));
            }
        }


        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")] // 🔒 Sadece Admin rolü
        public async Task<IActionResult> Delete(int id)
        {

            var response = await _mediator.Send(new GenreDeleteRequest() { Id = id });
            if (response.IsSuccessful)
                return NoContent();

            return BadRequest(response);
        }

        [HttpPut]
        [Authorize(Roles = "Admin")] // 🔒 Sadece Admin rolü
        public async Task<IActionResult> Put(GenreUpdateRequest request)
        {
            if (ModelState.IsValid)
            {
                // Send the update request to MediatR, which will route it to the appropriate handler (GroupUpdateHandler).
                var response = await _mediator.Send(request);

                // If the group was updated successfully
                if (response.IsSuccessful)
                { 
                    return NoContent();
                }

                return BadRequest(response);
            }

            // If the model state is invalid, return HTTP 400 Bad Request with validation error details.
            return BadRequest(ModelState);
        }


    }
}
