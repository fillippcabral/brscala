namespace Branef.BRPlantao.Application.Localities.DTOs
{
    public record AddressDto
    {
        public int Number { get; init; }
        public string CityName { get; init; }
        public string StateName { get; init; }
        public string StateAcronym { get; init; }
        public string? ZipCode { get; init; }
        public string? Street { get; init; }
        public string? Neighborhood { get; init; }
        public string? Complement { get; init; }
    }
}
