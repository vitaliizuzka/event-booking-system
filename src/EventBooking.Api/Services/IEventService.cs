using EventBooking.Api.Dtos;

namespace EventBooking.Api.Services
{
    public interface IEventService
    {
        IReadOnlyCollection<EventResponse> GetAll();
        EventResponse? GetById(Guid id);
        EventResponse Create(CreateEventRequest CreateRequest);
        EventResponse? Update(Guid id, UpdateEventRequest UpdateRequest);
        bool Delete(Guid id);
    }
}
