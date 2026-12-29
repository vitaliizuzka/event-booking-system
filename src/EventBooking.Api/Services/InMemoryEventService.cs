using EventBooking.Api.Dtos;
using EventBooking.Api.Models;
using System.Collections.Concurrent;

namespace EventBooking.Api.Services
{
    public class InMemoryEventService : IEventService
    {
        private readonly ConcurrentDictionary<Guid, Event> _events = new();

        public EventResponse Create(CreateEventRequest createRequest)
        {
            var evt = new Event
            {
                Id = Guid.NewGuid(),
                Title = createRequest.Title,
                Description = createRequest.Description,
                StartAt = createRequest.StartAt!.Value,
                EndAt = createRequest.EndAt!.Value,
            };

            _events[evt.Id] = evt;

            return MapEventToEventResponse(evt);
        }

        public bool Delete(Guid id)
        {
            return _events.TryRemove(id, out _);
        }

        public IReadOnlyCollection<EventResponse> GetAll()
        {
            return _events.Values
                 .Select(MapEventToEventResponse)
                 .ToList();
        }

        public EventResponse? GetById(Guid id)
        {
            return _events.TryGetValue(id, out var ev)
            ? MapEventToEventResponse(ev)
            : null;
        }

        public EventResponse? Update(Guid id, UpdateEventRequest updateRequest)
        {
            if (!_events.TryGetValue(id, out var editEvent))
            {
                return null;
            }

            editEvent.Title = updateRequest.Title;
            editEvent.Description = updateRequest.Description;
            editEvent.StartAt = updateRequest.StartAt!.Value;
            editEvent.EndAt = updateRequest.EndAt!.Value;

            return MapEventToEventResponse(editEvent);
        }

        private static EventResponse MapEventToEventResponse(Event evt)
        {
            return new EventResponse(evt.Id,
                evt.Title,
                evt.Description,
                evt.StartAt,
                evt.EndAt
            );
        }

    }
}
