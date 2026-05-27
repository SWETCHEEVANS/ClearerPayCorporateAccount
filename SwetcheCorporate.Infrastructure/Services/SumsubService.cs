using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace SwetcheCorporate.Infrastructure.Services
{
    public interface ISumsubService
    {
        Task<string?> CreateApplicantAndGetTokenAsync(string externalUserId, string levelName);
    }

    public class SumsubService : ISumsubService
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<SumsubService> _logger;
        private readonly string _appToken;
        private readonly string _secretKey;

        public SumsubService(HttpClient httpClient, IConfiguration config, ILogger<SumsubService> logger)
        {
            _httpClient = httpClient;
            _logger = logger;
            _appToken = config["SumsubSettings:AppToken"]!;
            _secretKey = config["SumsubSettings:SecretKey"]!;
            _httpClient.BaseAddress = new Uri(config["SumsubSettings:BaseUrl"]!);
        }

        public async Task<string?> CreateApplicantAndGetTokenAsync(string externalUserId, string levelName)
        {
            try
            {
                // Step A: Create an Applicant ID inside Sumsub for the Stakeholder
                string applicantId = await CreateApplicantAsync(externalUserId, levelName);
                if (string.IsNullOrEmpty(applicantId)) return null;

                // Step B: Generate an SDK Access Token for that specific Applicant
                return await GenerateSdkAccessTokenAsync(externalUserId, levelName);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Sumsub workflow failed for External User ID: {UserId}", externalUserId);
                return null;
            }
        }

        private async Task<string> CreateApplicantAsync(string externalUserId, string levelName)
        {
            var urlPath = $"/resources/applicants?levelName={levelName}";
            var payload = new { externalUserId };
            var jsonPayload = JsonSerializer.Serialize(payload);
            
            var request = new HttpRequestMessage(HttpMethod.Post, urlPath)
            {
                Content = new StringContent(jsonPayload, Encoding.UTF8, "application/json")
            };

            AddAuthenticationHeaders(request, urlPath, HttpMethod.Post.Method, jsonPayload);

            var response = await _httpClient.SendAsync(request);
            var responseContent = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogError("Sumsub applicant creation failed. Status: {Status}, Response: {Resp}", response.StatusCode, responseContent);
                throw new Exception("Failed to register applicant within Sumsub directory.");
            }

            using var doc = JsonDocument.Parse(responseContent);
            return doc.RootElement.GetProperty("id").GetString()!;
        }

        private async Task<string?> GenerateSdkAccessTokenAsync(string externalUserId, string levelName)
        {
            var urlPath = $"/resources/accessTokens?userId={externalUserId}&levelName={levelName}";
            
            var request = new HttpRequestMessage(HttpMethod.Post, urlPath);
            AddAuthenticationHeaders(request, urlPath, HttpMethod.Post.Method, string.Empty);

            var response = await _httpClient.SendAsync(request);
            var responseContent = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogError("Sumsub token generation failed. Status: {Status}, Response: {Resp}", response.StatusCode, responseContent);
                return null;
            }

            using var doc = JsonDocument.Parse(responseContent);
            return doc.RootElement.GetProperty("token").GetString();
        }

        private void AddAuthenticationHeaders(HttpRequestMessage request, string urlPath, string httpMethod, string body)
        {
            var timestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString();
            var signatureData = timestamp + httpMethod.ToUpper() + urlPath + body;

            byte[] keyBytes = Encoding.UTF8.GetBytes(_secretKey);
            byte[] messageBytes = Encoding.UTF8.GetBytes(signatureData);

            using var hmac = new HMACSHA256(keyBytes);
            byte[] hashBytes = hmac.ComputeHash(messageBytes);
            var signature = BitConverter.ToString(hashBytes).Replace("-", "").ToLower();

            request.Headers.Add("X-App-Token", _appToken);
            request.Headers.Add("X-App-Access-Ts", timestamp);
            request.Headers.Add("X-App-Access-Sig", signature);
        }
    }
}