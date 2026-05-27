using System.Net.Http.Json;
using Microsoft.Extensions.Options;
using SwetcheCorporate.Application.DTOs.External;
using SwetcheCorporate.Application.Interfaces;
using SwetcheCorporate.Domain.Config;

namespace SwetcheCorporate.Infrastructure.Integrations;

public class ProvidusService : IProvidusService
{
    private readonly HttpClient _httpClient;
    private readonly ProvidusConfig _config;

    public ProvidusService(HttpClient httpClient, IOptions<ProvidusConfig> options)
    {
        _httpClient = httpClient;
        _config = options.Value;
        
        _httpClient.BaseAddress = new Uri(_config.BaseUrl);
        // Providus usually uses a Client-Id and an X-Auth-Signature
        _httpClient.DefaultRequestHeaders.Add("Client-Id", _config.ClientId);
        _httpClient.DefaultRequestHeaders.Add("X-Auth-Signature", _config.Signature);
    }

    public async Task<VirtualAccountResponse> CreateVirtualAccountAsync(VirtualAccountRequest request)
    {
        try
        {
            // Endpoint for dedicated virtual account creation
            var response = await _httpClient.PostAsJsonAsync("api/PiPCreateReservedAccount", request);

            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<VirtualAccountResponse>() 
                       ?? new VirtualAccountResponse { RequestStatus = false, ResponseMessage = "Invalid API response" };
            }

            return new VirtualAccountResponse { RequestStatus = false, ResponseMessage = "Providus API Error" };
        }
        catch (Exception ex)
        {
            return new VirtualAccountResponse { RequestStatus = false, ResponseMessage = ex.Message };
        }
    }
}