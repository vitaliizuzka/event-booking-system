using System.ComponentModel.DataAnnotations;

namespace EventBooking.Api.Dtos
{
    public record CreateEventRequest : IValidatableObject
    {
        [Required(ErrorMessage = "Title is required")]
        public string Title { get; init; } = string.Empty;
        public string? Description {  get; init; }
        [Required(ErrorMessage ="StartAt is required")]
        public DateTime? StartAt { get; init; }
        [Required(ErrorMessage = "EndAt is required")]
        public DateTime? EndAt { get; init; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (StartAt.HasValue && EndAt.HasValue && EndAt.Value <= StartAt.Value)
            {
                yield return new ValidationResult(
                    "EndAt must be after StartAt",
                    [nameof(EndAt)]);
            }
        }
    }
}
