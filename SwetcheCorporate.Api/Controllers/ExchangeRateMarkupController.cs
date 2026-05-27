using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SwetcheCorporate.Application.DTOs;
using SwetcheCorporate.Application.Interfaces;
using SwetcheCorporate.Domain.Entities;

namespace SwetcheCorporate.API.Controllers
{
    [ApiController]
    [Route("api/exchange-rate-markups")]
    [Authorize]
    public class ExchangeRateMarkupController : ControllerBase
    {
        private readonly IExchangeRateService _service;

        public ExchangeRateMarkupController(IExchangeRateService service)
        {
            _service = service;
        }

        /// <summary>
        /// Create a new exchange rate markup
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<ServiceResponse<bool>>> Create(
            [FromBody] CreateExchangeRateMarkup request,
            CancellationToken ct
        )
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _service.CreateMarkup(request, ct);

            return result.Code switch
            {
                200 => Ok(result),
                400 => BadRequest(result),
                409 => Conflict(result),
                _ => StatusCode(500, result),
            };
        }

        /// <summary>
        /// Get all exchange rate markups
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<ServiceResponse<List<ExchangeRateMarkup>>>> GetAll(
            CancellationToken ct
        )
        {
            var result = await _service.GetAllExchangeRateMarkupAsync(ct);

            return result.Code == 200 ? Ok(result) : StatusCode(result.Code, result);
        }

        /// <summary>
        /// Get a markup by alias
        /// </summary>
        [HttpGet("{alias}")]
        public async Task<ActionResult<ServiceResponse<ExchangeRateMarkup>>> GetByAlias(
            string alias,
            CancellationToken ct
        )
        {
            var result = await _service.GetExchangeRateByAliasAsync(alias, ct);

            return result.Code switch
            {
                200 => Ok(result),
                404 => NotFound(result),
                _ => StatusCode(500, result),
            };
        }

        /// <summary>
        /// Update a markup by alias
        /// </summary>
        [HttpPut("{alias}")]
        public async Task<ActionResult<ServiceResponse<bool>>> Update(
            string alias,
            [FromBody] UpdateExchangeRateMarkup request,
            CancellationToken ct
        )
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _service.UpdateExchangeRateMarkupAsync(alias, request, ct);

            return result.Code switch
            {
                200 => Ok(result),
                400 => BadRequest(result),
                404 => NotFound(result),
                409 => Conflict(result),
                _ => StatusCode(500, result),
            };
        }

        /// <summary>
        /// Delete a markup by alias
        /// </summary>
        [HttpDelete("{alias}")]
        public async Task<ActionResult<ServiceResponse<bool>>> Delete(
            string alias,
            CancellationToken ct
        )
        {
            var result = await _service.RemoveMarkupAsync(alias, ct);

            return result.Code switch
            {
                200 => Ok(result),
                404 => NotFound(result),
                _ => StatusCode(500, result),
            };
        }
    }
}
