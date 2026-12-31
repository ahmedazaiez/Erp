using System.Net;
using Erp.Sales.Application.Interfaces;

namespace Erp.Sales.Infrastructure.Http;

public sealed class ClientsClient(IHttpClientFactory http) : IClientsClient
{
    public async Task<bool> ExistsAsync(int clientId, CancellationToken ct)
    {
        var response = await http.CreateClient("clients").GetAsync($"/api/clients/{clientId}", ct);
        if (response.StatusCode == HttpStatusCode.NotFound) return false;
        response.EnsureSuccessStatusCode();
        return true;
    }
}
