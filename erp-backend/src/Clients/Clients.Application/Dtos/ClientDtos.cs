namespace Erp.Clients.Application.Dtos;

public sealed record ClientInput(string Name, string? Email, string? Phone);
public sealed record ClientDto(int Id, string Name, string? Email, string? Phone);
