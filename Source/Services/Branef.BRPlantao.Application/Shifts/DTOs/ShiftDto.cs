namespace Branef.BRPlantao.Application.Shifts.DTOs
{
    public record ShiftDto
    {
        public Guid Id { get; init; }
        public string Name { get; init; }
        public TimeSpan StartTime { get; init; }
        public TimeSpan EndTime { get; init; }
        public string? ColorHex { get; init; }
    }
}
