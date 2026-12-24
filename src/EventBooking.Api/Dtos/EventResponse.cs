namespace EventBooking.Api.Dtos
{
    public class EventResponse
    {
        public record EvenResponce(
            Guid Id,
            string Title,
            DateTime StartAt,
            DateTime EndAt);
    }
}
