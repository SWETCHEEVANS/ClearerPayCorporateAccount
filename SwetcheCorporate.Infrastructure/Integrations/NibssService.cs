using System.Net.Http.Json;
using Microsoft.Extensions.Options;
using SwetcheCorporate.Application.DTOs.External;
using SwetcheCorporate.Application.Interfaces;
using SwetcheCorporate.Domain.Config;

namespace SwetcheCorporate.Infrastructure.Integrations;

public class NibssService : INibssService
{
    private readonly HttpClient _httpClient;
    private readonly NibssConfig _config;

    public NibssService(HttpClient httpClient, IOptions<NibssConfig> options)
    {
        _httpClient = httpClient;
        _config = options.Value;
        
        // Setup the client using config values
        _httpClient.BaseAddress = new Uri(_config.BaseUrl);
        _httpClient.DefaultRequestHeaders.Add("x-api-key", _config.ApiKey);
    }

    
    public async Task<NinVerificationResponse> VerifyNinAsync(NinVerificationRequest request)
    {
        try 
        {
            // We pass the entire 'request' DTO as the JSON body
            var response = await _httpClient.PostAsJsonAsync("api/v1/verify/nin", request);
            
            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<NinVerificationResponse>() 
                       ?? new NinVerificationResponse { IsSuccess = false, Message = "Empty response from NIBSS" };
            }

            return new NinVerificationResponse { IsSuccess = false, Message = "NIN Verification failed" };
        }
        catch (Exception ex)
        {
            return new NinVerificationResponse { IsSuccess = false, Message = $"Connection Error: {ex.Message}" };
        }
    }
    public async Task<NinVerificationResponse> VerifyNinAsync(string nin, string firstName, string lastName)
    {
        // Now using the base address and headers configured from appsettings
        var response = await _httpClient.PostAsJsonAsync("api/v1/verify/nin", new { nin, firstName, lastName });
        
        return new NinVerificationResponse { 
            IsSuccess = response.IsSuccessStatusCode, 
            Message = response.IsSuccessStatusCode ? "Verified" : "Failed" 
        };
    }

    public async Task<BusinessVerificationResponse> VerifyBusinessAsync(BusinessVerificationRequest request)
{
    try
    {
        // Using the DTO directly for the POST body
        var response = await _httpClient.PostAsJsonAsync("api/v1/verify/cac", request);

        if (response.IsSuccessStatusCode)
        {
            return await response.Content.ReadFromJsonAsync<BusinessVerificationResponse>() 
                   ?? new BusinessVerificationResponse { IsSuccess = false, Message = "Empty response" };
        }

        return new BusinessVerificationResponse { IsSuccess = false, Message = "CAC verification failed" };
    }
    catch (Exception ex)
    {
        return new BusinessVerificationResponse { IsSuccess = false, Message = ex.Message };
    }
}
    
}