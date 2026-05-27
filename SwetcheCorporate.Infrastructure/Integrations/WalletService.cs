using System.Net.Http.Headers;
using System.Net.Http.Json;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using SwetcheCorporate.Application.DTOs;
using SwetcheCorporate.Application.DTOs.SwetchWalletDTOs;
using SwetcheCorporate.Application.Interfaces;

namespace SwetcheCorporate.Infrastructure.Integrations;

public class WalletService : IWalletService
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<WalletService> _logger;
    private readonly IConfiguration _config;

    public WalletService(
        HttpClient httpClient,
        ILogger<WalletService> logger,
        IConfiguration config
    )
    {
        _httpClient = httpClient;
        _logger = logger;
        _config = config;
    }

    public async Task<ServiceResponse<bool>> RegisterNewAccountAsync(OpenWalletRequest request)
    {
        try
        {
            // 1. Get the Token
            var token = await GetAuthTokenAsync();
            if (string.IsNullOrEmpty(token))
            {
                return new ServiceResponse<bool>
                {
                    Code = 401,
                    Message = "Could not authenticate with Wallet System",
                    Data = false,
                };
            }

            // 2. Prepare the Request (Thread-safe way)
            var httpRequest = new HttpRequestMessage(HttpMethod.Post, "/wallet/open-account");
            httpRequest.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            httpRequest.Content = JsonContent.Create(request);

            // 3. Send the Request
            var response = await _httpClient.SendAsync(httpRequest);

            if (response.IsSuccessStatusCode)
            {
                return new ServiceResponse<bool>
                {
                    Code = 200,
                    Message = "Account registered in wallet successfully",
                    Data = true,
                };
            }

            // 4. Handle API Failure (Read the error message from the wallet system if possible)
            var errorContent = await response.Content.ReadAsStringAsync();
            return new ServiceResponse<bool>
            {
                Code = (int)response.StatusCode,
                Message = $"Wallet System rejected request: {errorContent}",
                Data = false,
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error calling Wallet Platform for account registration");
            return new ServiceResponse<bool>
            {
                Code = 500,
                Message = "Internal server error connecting to Wallet System",
                Data = false,
            };
        }
    }

    public async Task<ServiceResponse<bool>> SynchronizeBalanceAsync(WalletUpdateDto updateDto)
    {
        try
        {
            // Sending the SUCCESS/FAILED/REVERSED status to the wallet
            var response = await _httpClient.PostAsJsonAsync(
                "api/wallets/update-balance",
                updateDto
            );

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                _logger.LogError("Wallet Balance Sync Failed: {Error}", error);
                return new ServiceResponse<bool>
                {
                    Code = (int)response.StatusCode,
                    Message = "Wallet ledger update failed",
                    Data = false,
                };
            }

            return new ServiceResponse<bool>
            {
                Code = 200,
                Message = "Ledger updated",
                Data = true,
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error calling Wallet Platform for balance sync");
            return new ServiceResponse<bool>
            {
                Code = 500,
                Message = ex.Message,
                Data = false,
            };
        }
    }

    public async Task<ServiceResponse<WalletTransResponse>> CreditCustomerWalletAsync(
        WalletTransRequest request
    )
    {
        try
        {
            var token = await GetAuthTokenAsync();
            if (string.IsNullOrEmpty(token))
            {
                return new ServiceResponse<WalletTransResponse>
                {
                    Code = 401,
                    Message = "Could not authenticate with Wallet System",
                    Data = new WalletTransResponse { IsSuccess = false },
                };
            }

            var httpRequest = new HttpRequestMessage(HttpMethod.Post, "/wallet/inflow");
            httpRequest.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            httpRequest.Content = JsonContent.Create(request);

            var response = await _httpClient.SendAsync(httpRequest);

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                return new ServiceResponse<WalletTransResponse>
                {
                    Code = (int)response.StatusCode,
                    Message = $"External System Error: {error}",
                    Data = new WalletTransResponse { IsSuccess = false },
                };
            }

            // Logic fix: Read the transaction ID and return a success ServiceResponse
            var transId = await response.Content.ReadFromJsonAsync<string>();
            return new ServiceResponse<WalletTransResponse>
            {
                Code = 200,
                Message = "Wallet credited successfully",
                Data = new WalletTransResponse
                {
                    IsSuccess = true,
                    TransactionId = transId,
                    Message = "Success",
                },
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Failed to credit external wallet for {Acc}",
                request.accountNumber
            );
            return new ServiceResponse<WalletTransResponse>
            {
                Code = 500,
                Message = ex.Message,
                Data = new WalletTransResponse { IsSuccess = false },
            };
        }
    }

    public async Task<ServiceResponse<WalletTransResponse>> DebitCustomerWalletAsync(
        WalletTransRequest request
    )
    {
        try
        {
            var token = await GetAuthTokenAsync();
            if (string.IsNullOrEmpty(token))
            {
                return new ServiceResponse<WalletTransResponse>
                {
                    Code = 401,
                    Message = "Could not authenticate with Wallet System",
                    Data = new WalletTransResponse { IsSuccess = false },
                };
            }

            var httpRequest = new HttpRequestMessage(HttpMethod.Post, "/wallet/outflow");
            httpRequest.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            httpRequest.Content = JsonContent.Create(request);

            var response = await _httpClient.SendAsync(httpRequest);

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                return new ServiceResponse<WalletTransResponse>
                {
                    Code = (int)response.StatusCode,
                    Message = $"External System Error: {error}",
                    Data = new WalletTransResponse { IsSuccess = false },
                };
            }

            var transId = await response.Content.ReadFromJsonAsync<string>();
            return new ServiceResponse<WalletTransResponse>
            {
                Code = 200,
                Message = "Wallet debited successfully",
                Data = new WalletTransResponse
                {
                    IsSuccess = true,
                    TransactionId = transId,
                    Message = "Success",
                },
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Failed to debit external wallet for {Acc}",
                request.accountNumber
            );
            return new ServiceResponse<WalletTransResponse>
            {
                Code = 500,
                Message = ex.Message,
                Data = new WalletTransResponse { IsSuccess = false },
            };
        }
    }

    public async Task<ServiceResponse<ExternalBalanceResponse>> GetCustomerBalanceAsync(
        ExternalBalanceRequest request
    )
    {
        try
        {
            // 1. Authenticate and Get Token
            var token = await GetAuthTokenAsync();
            if (string.IsNullOrEmpty(token))
            {
                return new ServiceResponse<ExternalBalanceResponse>
                {
                    Code = 401,
                    Message = "Could not authenticate with Wallet System",
                    Data = new ExternalBalanceResponse { IsSuccess = false },
                };
            }

            // 2. Prepare the Request
            var httpRequest = new HttpRequestMessage(HttpMethod.Post, "/wallet/balance");
            httpRequest.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            httpRequest.Content = JsonContent.Create(request);

            // 3. Send the Request
            var response = await _httpClient.SendAsync(httpRequest);

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                return new ServiceResponse<ExternalBalanceResponse>
                {
                    Code = (int)response.StatusCode,
                    Message = $"External Wallet System Error: {error}",
                    Data = new ExternalBalanceResponse { IsSuccess = false },
                };
            }

            // 4. Parse the Successful Response
            var balanceData = await response.Content.ReadFromJsonAsync<ExternalBalanceResponse>();

            if (balanceData == null)
            {
                return new ServiceResponse<ExternalBalanceResponse>
                {
                    Code = 500,
                    Message = "Invalid response format from wallet system",
                    Data = new ExternalBalanceResponse { IsSuccess = false },
                };
            }

            return new ServiceResponse<ExternalBalanceResponse>
            {
                Code = 200,
                Message = "Balance retrieved successfully",
                Data = balanceData,
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching balance for {Acc}", request.accountNumber);
            return new ServiceResponse<ExternalBalanceResponse>
            {
                Code = 500,
                Message = $"Internal Error: {ex.Message}",
                Data = new ExternalBalanceResponse { IsSuccess = false },
            };
        }
    }

    public async Task<ServiceResponse<IEnumerable<CurrencyResponseDto>>> GetAllCurrenciesAsync()
    {
        try
        {
            var token = await GetAuthTokenAsync();
            var httpRequest = new HttpRequestMessage(HttpMethod.Get, "/admin/currencies/getall");
            httpRequest.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var response = await _httpClient.SendAsync(httpRequest);

            if (response.IsSuccessStatusCode)
            {
                var data = await response.Content.ReadFromJsonAsync<
                    IEnumerable<CurrencyResponseDto>
                >();
                return new ServiceResponse<IEnumerable<CurrencyResponseDto>>
                {
                    Code = 200,
                    Message = "Currencies fetched",
                    Data = data ?? Enumerable.Empty<CurrencyResponseDto>(),
                };
            }

            return new ServiceResponse<IEnumerable<CurrencyResponseDto>>
            {
                Code = (int)response.StatusCode,
                Message = "Failed to fetch currencies",
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching currencies from Wallet System");
            return new ServiceResponse<IEnumerable<CurrencyResponseDto>>
            {
                Code = 500,
                Message = ex.Message,
            };
        }
    }

    public async Task<ServiceResponse<CurrencyResponseDto>> CreateCurrencyAsync(
        CreateCurrencyDto request
    )
    {
        try
        {
            var token = await GetAuthTokenAsync();
            var httpRequest = new HttpRequestMessage(
                HttpMethod.Post,
                "/admin/currencies/add-currency"
            );
            httpRequest.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            httpRequest.Content = JsonContent.Create(request);

            var response = await _httpClient.SendAsync(httpRequest);
            var content = await response.Content.ReadFromJsonAsync<CurrencyResponseDto>();

            return new ServiceResponse<CurrencyResponseDto>
            {
                Code = (int)response.StatusCode,
                Message = response.IsSuccessStatusCode
                    ? "Currency created"
                    : "Failed to create currency",
                Data = content,
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating currency");
            return new ServiceResponse<CurrencyResponseDto> { Code = 500, Message = ex.Message };
        }
    }

    public async Task<ServiceResponse<bool>> UpdateCurrencyRateAsync(
        string code,
        UpdateCurrencyRateDto request
    )
    {
        try
        {
            var token = await GetAuthTokenAsync();
            var httpRequest = new HttpRequestMessage(
                HttpMethod.Patch,
                $"/api/currencies/{code}/rate"
            );
            httpRequest.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            httpRequest.Content = JsonContent.Create(request);

            var response = await _httpClient.SendAsync(httpRequest);

            return new ServiceResponse<bool>
            {
                Code = (int)response.StatusCode,
                Message = response.IsSuccessStatusCode ? "Rate updated" : "Rate update failed",
                Data = response.IsSuccessStatusCode,
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating currency rate for {Code}", code);
            return new ServiceResponse<bool>
            {
                Code = 500,
                Message = ex.Message,
                Data = false,
            };
        }
    }

    public async Task<ServiceResponse<List<WalletDetailDto>>> GetAllCustomerWalletsAsync(
        GetCustomerWalletDto req
    )
    {
        try
        {
            var token = await GetAuthTokenAsync();
            var httpRequest = new HttpRequestMessage(
                HttpMethod.Post,
                "/wallet/wallets-by-customer"
            );
            httpRequest.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var response = await _httpClient.SendAsync(httpRequest);

            if (response.IsSuccessStatusCode)
            {
                var data = await response.Content.ReadFromJsonAsync<IEnumerable<WalletDetailDto>>();
                return new ServiceResponse<List<WalletDetailDto>>
                {
                    Code = 200,
                    Message = "Currencies fetched",
                    Data = data?.ToList() ?? new List<WalletDetailDto>(),
                };
            }

            return new ServiceResponse<List<WalletDetailDto>>
            {
                Code = (int)response.StatusCode,
                Message = "Failed to fetch currencies",
                Data = new List<WalletDetailDto>(),
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching currencies from Wallet System");
            return new ServiceResponse<List<WalletDetailDto>>
            {
                Code = 500,
                Message = ex.Message,
                Data = new List<WalletDetailDto>(),
            };
        }
    }

    public async Task<string> GetAuthTokenAsync()
    {
        var authPayload = new WalletAuthRequest
        {
            AppId = _config["ExternalServices:SwetcheWallet:AppId"],
            AppKey = _config["ExternalServices:SwetcheWallet:AppKey"],
        };

        var response = await _httpClient.PostAsJsonAsync("/auth/token", authPayload);

        if (!response.IsSuccessStatusCode)
            return string.Empty;

        var result = await response.Content.ReadFromJsonAsync<WalletAuthResponse>();
        return result?.Token ?? string.Empty;
    }
}
