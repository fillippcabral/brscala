namespace Branef.BRPlantao.Application.UserDoctors.DTOs
{
    public record UserDoctorDto
    {
        public string? Id { get; init; }
        public string? ProfilePictureUrl { get; init; }
        public string? Name { get; init; }
        public string? CRM { get; init; }
        public string? SpecialtyName { get; init; }
    }
}
