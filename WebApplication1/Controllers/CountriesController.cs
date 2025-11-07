using A_Tech_Task.Helper_Class;
using A_Tech_Task.Interfaces;
using A_Tech_Task.Models;
using A_Tech_Task.Services;
using Microsoft.AspNetCore.Mvc;

namespace A_Tech_Task.Controllers
{
    [ApiController]
    [Route("api/countries")]
    public class CountriesController : ControllerBase
    {
        private readonly IBlockedCountryService _blockedService;

        public CountriesController(IBlockedCountryService blockedService)
        {
            _blockedService = blockedService;
        }

        [HttpGet("blocked")]
        public IActionResult GetBlockedCountries([FromQuery] int page = 1, [FromQuery] int pageSize = 10, [FromQuery] string? search = null)
        {
            if (page <= 0 || pageSize <= 0)
            {
                page = 1;
                pageSize = 10;
            }

            var countries = _blockedService.GetAll(search, page, pageSize);
            var totalCount = _blockedService.GetTotalCount(search);

            if (totalCount == 0)
                return Ok(ApiResponse<object>.Succeeded(new
                {
                    Page = page,
                    PageSize = pageSize,
                    TotalCount = 0,
                    TotalPages = 0,
                }, "No blocked countries found."));

            var paginated = new
            {
                Page = page,
                PageSize = pageSize,
                TotalCount = totalCount,
                TotalPages = (int)Math.Ceiling((double)totalCount / pageSize),
                Data = countries
            };

            return Ok(ApiResponse<object>.Succeeded(paginated));
        }


        [HttpPost("block")]
        public IActionResult BlockCountry([FromBody] CountryRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Code) || string.IsNullOrWhiteSpace(request.Name))
                return BadRequest(ApiResponse<string>.Fail("Country code and name are required."));

            if (!CountryValidator.IsValidCountryCode(request.Code))
                return BadRequest(ApiResponse<string>.Fail($"Invalid country code '{request.Code}'."));


            bool added = _blockedService.AddCountry(request.Code.ToUpper(), request.Name);
            if (!added)
                return Conflict(ApiResponse<string>.Fail("Country is already blocked."));

            return Ok(ApiResponse<string>.Succeeded($"Country {request.Name} ({request.Code.ToUpper()}) has been blocked."));
        }


        [HttpDelete("block/{countryCode}")]
        public IActionResult UnblockCountry(string countryCode)
        {
            if (string.IsNullOrWhiteSpace(countryCode))
                return BadRequest(ApiResponse<string>.Fail("Country code is required."));

            bool removed = _blockedService.RemoveCountry(countryCode.ToUpper());
            if (!removed)
                return NotFound(ApiResponse<string>.Fail("Country not found in blocked list."));

            return Ok(ApiResponse<string>.Succeeded($"Country {countryCode.ToUpper()} has been unblocked."));
        }

        [HttpPost("temporal-block")]
        public IActionResult TemporalBlock([FromBody] CountryRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Code) || string.IsNullOrWhiteSpace(request.Name))
                return BadRequest(ApiResponse<string>.Fail("Country code and name are required."));

            if (request.DurationMinutes < 1 || request.DurationMinutes > 1440)
                return BadRequest(ApiResponse<string>.Fail("Duration must be between 1 and 1440 minutes."));

            bool added = _blockedService.AddCountry(request.Code, request.Name, request.DurationMinutes);

            if (!added)
                return Conflict(ApiResponse<string>.Fail($"Country {request.Code} is already temporarily blocked."));

            return Ok(ApiResponse<string>.Succeeded($"Country {request.Name} ({request.Code}) has been temporarily blocked for {request.DurationMinutes} minutes."));
        }


    }
}
