using Movies.APP.Features.Genres;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Movies.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class GenresController : ControllerBase
    {
        private readonly IMediator _mediator;

        public GenresController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<IActionResult> Get([FromQuery] GenreQueryRequest request)
        {
            var response = await _mediator.Send(request);
            var list = await response.ToListAsync();
            if (list.Any())
                return Ok(list);
            return NoContent();
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var response = await _mediator.Send(new GenreQueryRequest());
            var item = await response.SingleOrDefaultAsync(r => r.Id == id);
            if (item is not null)
                return Ok(item);
            return NoContent();
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Post(GenreAddRequest request)
        {
            if (ModelState.IsValid)
            {
                var response = await _mediator.Send(request);
                if (response.IsSuccessful)
                    return Ok(response);
                ModelState.AddModelError("", response.Message);
            }
            return BadRequest(ModelState);
        }

        [HttpPut]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Put(GenreUpdateRequest request)
        {
            if (ModelState.IsValid)
            {
                var response = await _mediator.Send(request);
                if (response.IsSuccessful)
                    return Ok(response);
                ModelState.AddModelError("", response.Message);
            }
            return BadRequest(ModelState);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            if (ModelState.IsValid)
            {
                var response = await _mediator.Send(new GenreRemoveRequest { Id = id });
                if (response.IsSuccessful)
                    return Ok(response);
                ModelState.AddModelError("", response.Message);
            }
            return BadRequest(ModelState);
        }
    }
}
