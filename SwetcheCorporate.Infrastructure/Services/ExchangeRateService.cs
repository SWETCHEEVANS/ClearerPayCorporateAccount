using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SwetcheCorporate.Application.DTOs;
using SwetcheCorporate.Application.Interfaces;
using SwetcheCorporate.Domain.Entities;
using SwetcheCorporate.Infrastructure.Data;

namespace SwetcheCorporate.Infrastructure.Services
{
    public class ExchangeRateService : IExchangeRateService
    {
        private readonly SwetchDbContext _context;
        private readonly ILogger<ExchangeRateService> _logger;

        public ExchangeRateService(SwetchDbContext context, ILogger<ExchangeRateService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<ServiceResponse<bool>> CreateMarkup(
            CreateExchangeRateMarkup request,
            CancellationToken ct = default
        )
        {
            try
            {
                // ✅ Basic validation
                if (request.BaseCurrency == request.TargetCurrency)
                {
                    return new ServiceResponse<bool>
                    {
                        Code = 400,
                        Message = "Base and target currencies cannot be the same.",
                        Data = false,
                    };
                }

                if (request.RateMarkup < 0)
                {
                    return new ServiceResponse<bool>
                    {
                        Code = 400,
                        Message = "Rate markup cannot be negative.",
                        Data = false,
                    };
                }

                // ✅ Optional duplicate check (still add DB constraint!)
                var exists = await _context.ExchangeRateMarkup.AnyAsync(
                    x =>
                        x.BaseCurrency == request.BaseCurrency
                        && x.TargetCurrency == request.TargetCurrency
                        && x.Alias == request.Alias,
                    ct
                );

                if (exists)
                {
                    return new ServiceResponse<bool>
                    {
                        Code = 409,
                        Message = "Markup already exists for this currency pair and alias.",
                        Data = false,
                    };
                }

                var markup = new ExchangeRateMarkup
                {
                    BaseCurrency = request.BaseCurrency,
                    TargetCurrency = request.TargetCurrency,
                    RateMarkup = request.RateMarkup,
                    CreatedAt = DateTime.UtcNow,
                    CreatedBy = request.User,
                    Alias = request.Alias,
                };

                _context.ExchangeRateMarkup.Add(markup);
                await _context.SaveChangesAsync(ct);

                return new ServiceResponse<bool>
                {
                    Code = 200,
                    Message = "Currency markup added successfully.",
                    Data = true,
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error adding markup for alias {Alias}", request.Alias);

                return new ServiceResponse<bool>
                {
                    Code = 500,
                    Message = "Internal Server Error",
                    Data = false,
                };
            }
        }

        public async Task<ServiceResponse<List<ExchangeRateMarkup>>> GetAllExchangeRateMarkupAsync(
            CancellationToken ct = default
        )
        {
            try
            {
                var markup = await _context.ExchangeRateMarkup.AsNoTracking().ToListAsync();

                if (markup == null)
                {
                    return new ServiceResponse<List<ExchangeRateMarkup>>
                    {
                        Code = 404,
                        Message = "Exchange rate markup not found.",
                        Data = null,
                    };
                }

                return new ServiceResponse<List<ExchangeRateMarkup>>
                {
                    Code = 200,
                    Message = "Exchange rate markup retrieved successfully.",
                    Data = markup,
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving All markup");

                return new ServiceResponse<List<ExchangeRateMarkup>>
                {
                    Code = 500,
                    Message = "Internal Server Error",
                    Data = null,
                };
            }
        }

        public async Task<ServiceResponse<ExchangeRateMarkup>> GetExchangeRateByAliasAsync(
            string alias,
            CancellationToken ct = default
        )
        {
            try
            {
                var markup = await _context
                    .ExchangeRateMarkup.AsNoTracking()
                    .FirstOrDefaultAsync(x => x.Alias == alias, ct);

                if (markup == null)
                {
                    return new ServiceResponse<ExchangeRateMarkup>
                    {
                        Code = 404,
                        Message = "Exchange rate markup not found.",
                        Data = null,
                    };
                }

                return new ServiceResponse<ExchangeRateMarkup>
                {
                    Code = 200,
                    Message = "Exchange rate markup retrieved successfully.",
                    Data = markup,
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving markup for alias {Alias}", alias);

                return new ServiceResponse<ExchangeRateMarkup>
                {
                    Code = 500,
                    Message = "Internal Server Error",
                    Data = null,
                };
            }
        }

        public async Task<ServiceResponse<bool>> RemoveMarkupAsync(
            string alias,
            CancellationToken ct
        )
        {
            try
            {
                // 1. Find the specific beneficiary owned by this customer
                var markuprate = await _context.ExchangeRateMarkup.FirstOrDefaultAsync(b =>
                    b.Alias == alias
                );

                if (markuprate == null)
                {
                    _logger.LogWarning(
                        "Remove attempt failed: markup rate {Id} not found for markup {Cust}",
                        alias,
                        alias
                    );
                    return new ServiceResponse<bool>
                    {
                        Code = 404,
                        Message =
                            "markup record not found or you do not have permission to remove it.",
                        Data = false,
                    };
                }

                _context.ExchangeRateMarkup.Remove(markuprate);
                await _context.SaveChangesAsync();

                return new ServiceResponse<bool>
                {
                    Code = 200,
                    Message = "markup removed successfully.",
                    Data = true,
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error removing markuprate {Id}", alias);
                return new ServiceResponse<bool>
                {
                    Code = 500,
                    Message = "Internal Server Error",
                    Data = false,
                };
            }
        }

        public async Task<ServiceResponse<bool>> UpdateExchangeRateMarkupAsync(
            string alias,
            UpdateExchangeRateMarkup request,
            CancellationToken ct = default
        )
        {
            try
            {
                var markup = await _context.ExchangeRateMarkup.FirstOrDefaultAsync(
                    x => x.Alias == alias,
                    ct
                );

                if (markup == null)
                {
                    return new ServiceResponse<bool>
                    {
                        Code = 404,
                        Message = "Exchange rate markup not found.",
                        Data = false,
                    };
                }

                // Optional: prevent same currency pair
                if (request.BaseCurrency == request.TargetCurrency)
                {
                    return new ServiceResponse<bool>
                    {
                        Code = 400,
                        Message = "Base and target currencies cannot be the same.",
                        Data = false,
                    };
                }

                // Optional: check duplicate pair (excluding current record)
                var duplicate = await _context.ExchangeRateMarkup.AnyAsync(
                    x =>
                        x.BaseCurrency == request.BaseCurrency
                        && x.TargetCurrency == request.TargetCurrency
                        && x.Alias != alias,
                    ct
                );

                if (duplicate)
                {
                    return new ServiceResponse<bool>
                    {
                        Code = 409,
                        Message = "Another markup already exists for this currency pair.",
                        Data = false,
                    };
                }

                // 🔄 Update fields
                markup.BaseCurrency = request.BaseCurrency;
                markup.TargetCurrency = request.TargetCurrency;
                markup.RateMarkup = request.RateMarkup;
                markup.Alias = request.Alias;

                // (Assumes these fields exist in your entity)
                markup.UpdatedAt = DateTime.UtcNow;
                markup.UpdatedBy = request.UpdateBy;

                await _context.SaveChangesAsync(ct);

                return new ServiceResponse<bool>
                {
                    Code = 200,
                    Message = "Exchange rate markup updated successfully.",
                    Data = true,
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating markup for alias {Alias}", alias);

                return new ServiceResponse<bool>
                {
                    Code = 500,
                    Message = "Internal Server Error",
                    Data = false,
                };
            }
        }
    }
}
