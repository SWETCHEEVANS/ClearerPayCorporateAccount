using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using SwetcheCorporate.Application.DTOs;
using SwetcheCorporate.Application.DTOs.Tazapay;
using SwetcheCorporate.Application.Interfaces;

namespace SwetcheCorporate.Infrastructure.Integrations.Tazapay
{
    public class TazapayService : ITazapayService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _config;
        private readonly ILogger<TazapayService> _logger;

        public TazapayService(
            HttpClient httpClient,
            IConfiguration config,
            ILogger<TazapayService> logger
        )
        {
            _httpClient = httpClient;
            _config = config;
            _logger = logger;

            // Setup Basic Auth
            var apiKey = _config["Tazapay:ApiKey"];
            var apiSecret = _config["Tazapay:ApiSecret"];
            var authString = Convert.ToBase64String(
                Encoding.UTF8.GetBytes($"{apiKey}:{apiSecret}")
            );
            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(
                "Basic",
                authString
            );
        }

        public async Task<ServiceResponse<TazapayEntityResponse>> CreateTazapayEntityAsync(
            TazapayEntityRequest payload
        )
        {
            try
            {
                // Endpoint: POST /v3/entity
                var response = await _httpClient.PostAsJsonAsync("/entity", payload);

                if (!response.IsSuccessStatusCode)
                {
                    var error = await response.Content.ReadAsStringAsync();
                    _logger.LogError("Tazapay Entity Creation Failed: {Error}", error);
                    return new ServiceResponse<TazapayEntityResponse>
                    {
                        Code = (int)response.StatusCode,
                        Message = "Could not create Tazapay profile.",
                    };
                }

                var result = await response.Content.ReadFromJsonAsync<TazapayEntityResponse>();

                // Return the Tazapay Entity ID (e.g., ent_12345)
                return new ServiceResponse<TazapayEntityResponse>
                {
                    Code = 200,
                    Data = result,
                    Message = "Tazapay Entity created successfully.",
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Exception during Entity creation for {User}", payload.name);
                return new ServiceResponse<TazapayEntityResponse>
                {
                    Code = 500,
                    Message = "Internal server error.",
                };
            }
        }

        public async Task<ServiceResponse<TazapayCollectionResponse>> CreateVirtualAccountAsync(
            TazapayCollectionRequest request
        )
        {
            try
            {
                var response = await _httpClient.PostAsJsonAsync("/collection_account", request);

                if (!response.IsSuccessStatusCode)
                {
                    var error = await response.Content.ReadAsStringAsync();
                    return new ServiceResponse<TazapayCollectionResponse>
                    {
                        Code = (int)response.StatusCode,
                        Message = error,
                    };
                }
                //var result = await response.Content.ReadFromJsonAsync<dynamic>();
                var result = await response.Content.ReadFromJsonAsync<TazapayCollectionResponse>();
                var resp = new ServiceResponse<TazapayCollectionResponse>
                {
                    Code = 200,
                    Data = result,
                    Message = "Virtual account created successfully",
                };
                return resp;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Tazapay API Error");
                return new ServiceResponse<TazapayCollectionResponse>
                {
                    Code = 500,
                    Message = "Tazapay Connection Failed",
                };
            }
        }

        public async Task<ServiceResponse<TazapayBalanceResponse>> GetTazapayBalanceAsync(
            TazapayBalanceRequest request
        )
        {
            try
            {
                if (request.currency == null || string.IsNullOrEmpty(request.tazapay_entity_id))
                {
                    return new ServiceResponse<TazapayBalanceResponse>
                    {
                        Code = 404,
                        Message = "Tazapay entity not found for this user.",
                    };
                }

                var response = await _httpClient.GetAsync(
                    $"/balance_transaction/{request.tazapay_entity_id}"
                );

                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    _logger.LogError("Tazapay Balance Fetch Failed: {Error}", errorContent);
                    return new ServiceResponse<TazapayBalanceResponse>
                    {
                        Code = (int)response.StatusCode,
                        Message = "Could not retrieve balance from Tazapay.",
                    };
                }

                // 3. Parse the response
                var jsonResponse =
                    await response.Content.ReadFromJsonAsync<TazapayBalanceResponse>();

                if (jsonResponse?.data == null)
                {
                    return new ServiceResponse<TazapayBalanceResponse>
                    {
                        Code = 500,
                        Message = "Invalid response structure from Tazapay.",
                    };
                }

                return new ServiceResponse<TazapayBalanceResponse>
                {
                    Code = 200,
                    Data = jsonResponse,
                    Message = "Balance retrieved successfully.",
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Error fetching Tazapay balance for {User}",
                    request.tazapay_entity_id
                );
                return new ServiceResponse<TazapayBalanceResponse>
                {
                    Code = 500,
                    Message = "Internal system error fetching balance.",
                };
            }
        }

        public async Task<ServiceResponse<TazapayPayoutResponse>> ProcessExternalPayoutAsync(
            TazapayPayoutRequest req
        )
        {
            try
            {
                // 2. Call Tazapay Entity Payout Endpoint
                // Note: Using the Entity-specific disbursement path
                var response = await _httpClient.PostAsJsonAsync($"/payout", req);

                if (response.IsSuccessStatusCode)
                {
                    var payoutResponse =
                        await response.Content.ReadFromJsonAsync<TazapayPayoutResponse>();

                    return new ServiceResponse<TazapayPayoutResponse>
                    {
                        Code = 200,
                        Message = "Payout processed successfully.",
                        Data = payoutResponse,
                    };
                }
                else
                {
                    var error = await response.Content.ReadAsStringAsync();
                    //var result = await response.Content.ReadFromJsonAsync<dynamic>();
                    return new ServiceResponse<TazapayPayoutResponse>
                    {
                        Code = 500,
                        Message = "Error processing payout.",
                        Data = new TazapayPayoutResponse { status = "Failed", message = error },
                    };
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Foreign Payout Failed");
                return new ServiceResponse<TazapayPayoutResponse>
                {
                    Code = 500,
                    Message = "Error processing payout.",
                    Data = new TazapayPayoutResponse { status = "Failed", message = ex.Message },
                };
            }
        }

        public async Task<ServiceResponse<PayoutQuoteResponse>> GetPayoutQuoteAsync(
            TazapayQuoteRequest request
        )
        {
            try
            {
                // Use the relative path; the BaseAddress from Program.cs handles the rest
                var response = await _httpClient.PostAsJsonAsync("/payout/quote", request);

                if (!response.IsSuccessStatusCode)
                {
                    var error = await response.Content.ReadAsStringAsync();
                    _logger.LogWarning("Tazapay Quote Failed: {Error}", error);
                    return new ServiceResponse<PayoutQuoteResponse>
                    {
                        Code = (int)response.StatusCode,
                        Message = "Unable to fetch payout quote.",
                    };
                }

                var result = await response.Content.ReadFromJsonAsync<PayoutQuoteResponse>();

                return new ServiceResponse<PayoutQuoteResponse>
                {
                    Code = 200,
                    Data = result,
                    Message = "Quote retrieved successfully.",
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Exception during Tazapay Quote fetching");
                return new ServiceResponse<PayoutQuoteResponse>
                {
                    Code = 500,
                    Message = "Internal service error.",
                };
            }
        }

        public async Task<ServiceResponse<TazapayConfirmResponse>> ConfirmPayoutAsync(
            TazapayConfirmRequest req
        )
        {
            try
            {
                // Endpoint: POST /v3/payout/confirm
                var response = await _httpClient.PostAsJsonAsync(
                    $"/payout/{req.payout_id}/confirm",
                    req
                );

                if (!response.IsSuccessStatusCode)
                {
                    var error = await response.Content.ReadAsStringAsync();
                    _logger.LogError(
                        "Tazapay Payout Confirmation Failed for ID: {Id}. Error: {Error}",
                        req.payout_id,
                        error
                    );
                    return new ServiceResponse<TazapayConfirmResponse>
                    {
                        Code = (int)response.StatusCode,
                        Message = "Tazapay rejected the confirmation.",
                    };
                }

                var result = await response.Content.ReadFromJsonAsync<TazapayConfirmResponse>();

                return new ServiceResponse<TazapayConfirmResponse>
                {
                    Code = 200,
                    Data = result,
                    Message = "Payout successfully confirmed and is now processing.",
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Exception during Tazapay Payout Confirmation for {Id}",
                    req.payout_id
                );
                return new ServiceResponse<TazapayConfirmResponse>
                {
                    Code = 500,
                    Message = "Internal server error during confirmation.",
                };
            }
        }

        public async Task<ServiceResponse<CreateTazapayBeneficiaryResponse>> CreateBeneficiaryAsync(
            CreateTazapayBeneficiaryRequest dto,
            CancellationToken ct
        )
        {
            try
            {
                // Endpoint: POST /v3/beneficiary
                var response = await _httpClient.PostAsJsonAsync("/beneficiary", dto, ct);

                if (!response.IsSuccessStatusCode)
                {
                    var error = await response.Content.ReadAsStringAsync();
                    _logger.LogError("Tazapay Beneficiary Creation Failed: {Error}", error);
                    return new ServiceResponse<CreateTazapayBeneficiaryResponse>
                    {
                        Code = (int)response.StatusCode,
                        Message = "Failed to create beneficiary.",
                    };
                }

                var result =
                    await response.Content.ReadFromJsonAsync<CreateTazapayBeneficiaryResponse>(
                        cancellationToken: ct
                    );

                // We return the beneficiary_id (e.g., ben_12345) to be stored in Swetche DB
                return new ServiceResponse<CreateTazapayBeneficiaryResponse>
                {
                    Code = 200,
                    Data = result,
                    Message = "Beneficiary registered successfully.",
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating beneficiary for {Name}", dto.name);
                return new ServiceResponse<CreateTazapayBeneficiaryResponse>
                {
                    Code = 500,
                    Message = "Internal server error.",
                };
            }
        }

        public async Task<ServiceResponse<GetTazapayBeneficiaryResponse>> GetBeneficiaryAsync(
            string beneficiaryId,
            CancellationToken ct
        )
        {
            try
            {
                // Endpoint: GET /beneficiary/{beneficiary_id}
                var response = await _httpClient.GetAsync($"/beneficiary/{beneficiaryId}", ct);

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogWarning("Tazapay Beneficiary {Id} not found.", beneficiaryId);
                    return new ServiceResponse<GetTazapayBeneficiaryResponse>
                    {
                        Code = (int)response.StatusCode,
                        Message = "Beneficiary record not found.",
                    };
                }

                var result =
                    await response.Content.ReadFromJsonAsync<GetTazapayBeneficiaryResponse>(
                        cancellationToken: ct
                    );

                return new ServiceResponse<GetTazapayBeneficiaryResponse>
                {
                    Code = 200,
                    Data = result, // This contains bank details, status, etc.
                    Message = "Beneficiary details retrieved.",
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching beneficiary {Id}", beneficiaryId);
                return new ServiceResponse<GetTazapayBeneficiaryResponse>
                {
                    Code = 500,
                    Message = "Internal server error.",
                };
            }
        }

        public async Task<ServiceResponse<TazapayPayoutQuoteResponse>> CreatePayoutQuoteAsync(
            CreateTazapayBeneficiaryRequest dto,
            CancellationToken ct
        )
        {
            try
            {
                // Endpoint: POST /fx/quote
                var response = await _httpClient.PostAsJsonAsync("/fx/quote", dto, ct);

                if (!response.IsSuccessStatusCode)
                {
                    var error = await response.Content.ReadAsStringAsync();
                    _logger.LogError("Tazapay Payout Quote Creation Failed: {Error}", error);
                    return new ServiceResponse<TazapayPayoutQuoteResponse>
                    {
                        Code = (int)response.StatusCode,
                        Message = "Failed to create payout quote.",
                    };
                }

                var result = await response.Content.ReadFromJsonAsync<TazapayPayoutQuoteResponse>(
                    cancellationToken: ct
                );

                // We return the payout quote details to be stored in Swetche DB
                return new ServiceResponse<TazapayPayoutQuoteResponse>
                {
                    Code = 200,
                    Data = result,
                    Message = "Payout quote created successfully.",
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating payout quote for {Name}", dto.name);
                return new ServiceResponse<TazapayPayoutQuoteResponse>
                {
                    Code = 500,
                    Message = "Internal server error.",
                };
            }
        }

        // public async Task ProcessWebhookAsync(TazapayWebhookEvent webhook)
        // {
        //     switch (webhook.@event)
        //     {
        //         case "payout.succeeded":
        //             await HandlePayoutStatusUpdate(webhook.data, "Completed");
        //             break;

        //         case "payout.failed":
        //             await HandlePayoutStatusUpdate(webhook.data, "Failed");
        //             break;

        //         case "collection_account.received":
        //             await HandleIncomingFunds(webhook.data);
        //             break;

        //         case "entity.approved":
        //             await HandleEntityStatusUpdate(webhook.data, "Verified");
        //             break;

        //         case "entity.rejected":
        //             await HandleEntityStatusUpdate(webhook.data, "Rejected");
        //             break;
        //     }
        // }

        // private async Task HandlePayoutStatusUpdate(JsonElement data, string status)
        // {
        //     // Tazapay returns our Guid in the external_reference field
        //     var externalRef = data.GetProperty("external_reference").GetString();
        //     if (Guid.TryParse(externalRef, out Guid transactionRef))
        //     {
        //         var payout = await _context.PayoutMgrs.FirstOrDefaultAsync(p =>
        //             p.TransactionReference == transactionRef
        //         );

        //         if (payout != null)
        //         {
        //             payout.TransactionStatus = status;
        //             payout.UpdatedAt = DateTime.UtcNow.ToString("O");

        //             // If failed, you might want to log the specific reason
        //             if (status == "Failed" && data.TryGetProperty("failure_reason", out var reason))
        //             {
        //                 payout.Narration += $" | Error: {reason.GetString()}";
        //             }

        //             await _context.SaveChangesAsync();
        //             _logger.LogInformation(
        //                 "Payout {Ref} updated to {Status} via Webhook",
        //                 transactionRef,
        //                 status
        //             );
        //         }
        //     }
        // }

        // private async Task HandleIncomingFunds(JsonElement data)
        // {
        //     var entityId = data.GetProperty("entity_id").GetString();
        //     var amount = data.GetProperty("amount").GetDecimal();
        //     var currency = data.GetProperty("currency").GetString();

        //     // 1. Find the user associated with this Tazapay Entity
        //     var vaRecord = await _context.TazapayVirtualAccounts.FirstOrDefaultAsync(v =>
        //         v.TazapayEntityId == entityId && v.Currency == currency
        //     );

        //     if (vaRecord != null)
        //     {
        //         // 2. Credit the internal wallet (assuming you have an IWalletService)
        //         await _walletService.CreditWalletAsync(
        //             vaRecord.SwetcheID,
        //             currency,
        //             amount,
        //             "Global Collection Received"
        //         );

        //         _logger.LogInformation(
        //             "Successfully credited {Amount} {Curr} to User {Id}",
        //             amount,
        //             currency,
        //             vaRecord.SwetcheID
        //         );
        //     }
        // }
    }
}
