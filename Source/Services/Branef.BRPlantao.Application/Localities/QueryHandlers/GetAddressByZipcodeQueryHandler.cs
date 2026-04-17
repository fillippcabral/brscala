using Branef.BRPlantao.Integration.BrasilApi.Services;
using Branef.BRPlantao.SharedKernel.Exceptions;
using Conecti.Cqrs.Requests;
using Conecti.Data;
using Dapper;
using Microsoft.Extensions.Configuration;
using System.Data;

namespace Branef.BRPlantao.Application.Localities.QueryHandlers;

public class GetAddressByZipcodeQueryHandler(IGetAddressByZipcodeService getAddressByZipcodeService, IConfiguration configuration)
    : BaseDataAccess(configuration), IRequestHandler<GetAddressByZipcodeQuery, GetAddressByZipcodeResponse>
{
    private readonly IGetAddressByZipcodeService _getAddressByZipcode = getAddressByZipcodeService;

    public async Task<GetAddressByZipcodeResponse> HandleAsync(GetAddressByZipcodeQuery query)
    {
        var address = await _getAddressByZipcode.GetAddress(query.Zipcode)
           ?? throw new NotFoundException("GetAddressByZipcode", "Endereço não encontrado.");

        var stateId = await GetStateId(address.State).ConfigureAwait(false)
             ?? throw new NotFoundException("GetAddressByZipcode", "Endereço não encontrado.");

        var cityId = await GetCityId(stateId, address.City).ConfigureAwait(false)
             ?? throw new NotFoundException("GetAddressByZipcode", "Endereço não encontrado.");

        return new GetAddressByZipcodeResponse
        {
            Zipcode = address.Zipcode,
            State = address.State,
            StateId = stateId,
            City = address.City,
            CityId = cityId,
            Neighborhood = address.Neighborhood,
            Street = address.Street
        };
    }

    private async Task<int?> GetStateId(string stateAcronym)
    {
        if (string.IsNullOrWhiteSpace(stateAcronym))
        {
            return null;
        }

        const string sql = @"SELECT TOP (1) s.Id
                             FROM Localities.[State] s
                             WHERE s.Acronym = @stateAcronym
                             AND s.DeletedOn IS NULL";

        using var con = CreateConnection();
        var cmd = new CommandDefinition(sql, new { stateAcronym }, commandType: CommandType.Text);

        return await con.ExecuteScalarAsync<int?>(cmd).ConfigureAwait(false);
    }

    private async Task<int?> GetCityId(int stateId, string cityName)
    {
        if (string.IsNullOrWhiteSpace(cityName))
        {
            return null;
        }

        const string sql = @"SELECT TOP (1) c.Id
                             FROM Localities.[City] c
                             WHERE c.StateId = @stateId
                               AND c.[Name] = @cityName
                               AND c.DeletedOn IS NULL";

        using var con = CreateConnection();
        var cmd = new CommandDefinition(sql, new { stateId, cityName }, commandType: CommandType.Text);

        return await con.ExecuteScalarAsync<int?>(cmd).ConfigureAwait(false);
    }
}

public record GetAddressByZipcodeResponse : IRequestResult
{
    public string Zipcode { get; set; } = string.Empty;
    public string State { get; set; } = string.Empty;
    public int? StateId { get; set; }
    public string City { get; set; } = string.Empty;
    public int? CityId { get; set; }
    public string Neighborhood { get; set; } = string.Empty;
    public string Street { get; set; } = string.Empty;
}

public record GetAddressByZipcodeQuery(string Zipcode) : IRequest<GetAddressByZipcodeResponse>;