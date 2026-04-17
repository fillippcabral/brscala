namespace Branef.BRPlantao.Domain.Users.DTOs;

public record CreateUserDTO
{
    public string Name { get; set; }
    public string Email { get; set; }
    public string? Phone { get; set; }
    public string? Password { get; set; }
    public string? ConfirmPassword { get; set; }

    // BackOffice
    public bool? IsAdmin { get; set; }

    // Institution
    public bool? IsResponsible { get; set; }
    public Guid? InstitutionId { get; set; }
    public IEnumerable<Guid>? UnitIds { get; set; }

    //Doctor
    public string? CRM { get; set; }
    public string? CPF { get; set; }
    public int? StateId { get; set; }
    public int? CityId { get; set; }
}