using Erp.Clients.Application.Dtos;
using Erp.Clients.Domain.Entities;

namespace Erp.Clients.Application.Mappers;

public static class ClientMapper
{
    public static ClientDto ToDto(this Client client) =>
        new(client.Id, client.Name, client.Email, client.Phone);

    public static Client ToEntity(this ClientInput input) =>
        new() { Name = input.Name, Email = input.Email, Phone = input.Phone };
}
