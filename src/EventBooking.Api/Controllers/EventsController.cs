using EventBooking.Api.Dtos;
using EventBooking.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace EventBooking.Api.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class EventsController: ControllerBase
    {
        private readonly IEventService _eventService;

        public EventsController(IEventService eventService)
        {
            _eventService = eventService;
        }

        [HttpGet]
        [ProducesResponseType(typeof(IReadOnlyCollection<EventResponse>), StatusCodes.Status200OK)]
        public ActionResult<IReadOnlyCollection<EventResponse>> GetAll()
        {
            var events = _eventService.GetAll();
            return Ok(events);
        }

        [HttpGet("{id:guid}")]
        [ProducesResponseType(typeof(EventResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public ActionResult<EventResponse> GetById(Guid id)
        {
            var ev = _eventService.GetById(id);
            if (object.Equals(ev, null))
                return NotFound();

            return Ok(ev);
        }

        [HttpPost]
        [ProducesResponseType(typeof(EventResponse), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        public ActionResult<EventResponse> Create([FromBody] CreateEventRequest request)
        {
            var created = _eventService.Create(request);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpPut("{id:guid}")]
        [ProducesResponseType(typeof(EventResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public ActionResult<EventResponse> Update(Guid id, [FromBody] UpdateEventRequest request)
        {
            var updated = _eventService.Update(id, request);
            if (object.Equals(updated, null))
                return NotFound();

            return Ok(updated);
        }

        [HttpDelete("{id:guid}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public IActionResult Delete(Guid id)
        {
            var deleted = _eventService.Delete(id);
            if (!deleted)
                return NotFound();

            return NoContent();
        }
    }
}
