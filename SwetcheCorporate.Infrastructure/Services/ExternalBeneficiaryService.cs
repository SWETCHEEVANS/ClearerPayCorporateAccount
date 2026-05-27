using Microsoft.Extensions.Logging;
using SwetcheCorporate.Application.DTOs;
using SwetcheCorporate.Application.Interfaces;
using SwetcheCorporate.Infrastructure.Data;
using SwetcheCorporate.Infrastructure.Integrations.Tazapay;

namespace SwetcheCorporate.Infrastructure.Services
{
    public class ExternalBeneficiaryService : IExternalBeneficiaryService
    {
        private readonly SwetchDbContext _context;
        private readonly IBeneficiaryService _beneficiaryService;
        private readonly ITazapayService _tazapayService;
        private readonly ILogger<ExternalBeneficiaryService> _logger;

        public ExternalBeneficiaryService(
            SwetchDbContext context,
            IBeneficiaryService beneficiaryService,
            ILogger<ExternalBeneficiaryService> logger,
            ITazapayService tazapayService
        )
        {
            _context = context;
            _beneficiaryService = beneficiaryService;
            _logger = logger;
            _tazapayService = tazapayService;
        }

        // This service can have methods to manage external beneficiaries,
        // such as fetching from external APIs, syncing with local database, etc.
        public async Task<string> NewExternalBeneficiaryAsync(BeneficiaryDto dto)
        {
            var tazapayResponse = await _tazapayService.CreateBeneficiaryAsync(
                new Application.DTOs.Tazapay.CreateTazapayBeneficiaryRequest
                {
                    account_id = dto.CustomerId,
                    address = new Application.DTOs.Tazapay.Address
                    {
                        line1 = dto.Address,
                        country = dto.Country,
                    },
                    type = dto.BeneficiaryType,
                    email = dto.Email,
                    name = dto.AccountName,
                    phone = new Application.DTOs.Tazapay.Phone
                    {
                        number = dto.PhoneNumber,
                        calling_code = dto.DialCode,
                    },
                    destination_details = new Application.DTOs.Tazapay.DestinationDetails
                    {
                        bank = new Application.DTOs.Tazapay.Bank
                        {
                            account_number = dto.AccountNumber,
                            country = dto.Country,
                            bank_name = dto.BankName,
                            bank_codes = new Application.DTOs.Tazapay.TazapayPayoutBankCodes
                            {
                                swift_code = dto.SwiftCode ?? "",
                                aba_code = dto.ABACode ?? "",
                            },
                        },
                        type = "bank",
                    },
                    nationality = dto.Country,
                    tax_id = dto.TaxId,
                },
                CancellationToken.None
            );

            if (tazapayResponse.Code != 200 || tazapayResponse.Data == null)
            {
                _logger.LogError(
                    "Failed to Create beneficiary on Tazapay. ID: {Id}, Response Code: {Code}",
                    dto.BeneficiaryAlias,
                    tazapayResponse.Code
                );
                return "";
            }

            dto.ExternalId = tazapayResponse.Data.data.id;

            var addResult = await _beneficiaryService.AddBeneficiaryAsync(dto);

            if (addResult.Code != 200)
            {
                _logger.LogError(
                    "Failed to add beneficiary to local database. Tazapay ID: {Id}, Error: {Message}",
                    tazapayResponse.Data.data.id,
                    addResult.Message
                );
            }
            return tazapayResponse.Data.data.id;
        }
    }
}
