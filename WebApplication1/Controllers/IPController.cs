using A_Tech_Task.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace A_Tech_Task.Controllers.IP
{
    [ApiController]
    [Route("api/ip")]
    public class IpController : ControllerBase
    {
        private readonly IGeoLocationService _GeoLocationService;

        public IpController(IGeoLocationService geoLocationService)
        {
            _GeoLocationService = geoLocationService;
        }

        [HttpGet("lookup")]
        public async Task<IActionResult> Lookup([FromQuery] string? ipAddress)
        {
            // well work in production but now use manual IP
            ipAddress ??= HttpContext.Connection.RemoteIpAddress?.ToString();

            var result = await _GeoLocationService.LookupAsync(ipAddress);
            return result.Success
                    ? Ok(result)
                    : BadRequest(result);

        }

        [HttpGet("check-block")]
        public async Task<IActionResult> CheckBlock([FromQuery] string? ipAddress)
        {
            ipAddress ??= HttpContext.Connection.RemoteIpAddress?.ToString();
            var userAgent = Request.Headers["User-Agent"].ToString();

            var result = await _GeoLocationService.CheckBlockAsync(ipAddress, userAgent);

            if (result.Success && result.Data.IsBlocked)
                return Forbid($"Access denied. Country {result.Data.CountryCode} is blocked.");

            result.Message = "Access granted";
            return Ok(result);

        }

        [HttpGet("/api/logs/blocked-attempts")]
        public IActionResult GetBlockedAttempts([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
        {
            var logs = _GeoLocationService.GetBlockedAttempts(page, pageSize);
            return Ok(logs);
        }
    }
}
