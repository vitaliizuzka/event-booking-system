namespace EventBooking.Api.Dtos
{
    public record EventResponse(
        Guid Id,
        string Title,
        string? Description,
        DateTime StartAt,
        DateTime EndAt);
}
