using A_Tech_Task.Interfaces;
using A_Tech_Task.Models;
using Newtonsoft.Json;
using System.Collections.Concurrent;
using System.Net;
using System.Net.Http;

namespace A_Tech_Task.Services
{
    public class GeoLocationService : IGeoLocationService
    {
        private readonly IHttpClientFactory _HttpClientFactory;
        private readonly IConfiguration _Config;
        private readonly IBlockedCountryService _BlockedCountryService;

        public GeoLocationService(IHttpClientFactory httpClientFactory, IConfiguration config, IBlockedCountryService blockedCountryService)
        {
            _HttpClientFactory = httpClientFactory;
            _Config = config;
            _BlockedCountryService = blockedCountryService;
        }


        public async Task<ApiResponse<IpLookupResult?>> LookupAsync(string ipAddress)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(ipAddress))
                    return ApiResponse<IpLookupResult?>.Fail("IP address is required.");

                if (!IPAddress.TryParse(ipAddress, out _))
                    return ApiResponse<IpLookupResult?>.Fail("Invalid IP address format.");

                var apiKey = _Config["GeoApi:ApiKey"];

                var url = $"https://api.ipgeolocation.io/v2/ipgeo?apiKey={apiKey}&ip={ipAddress}";

                var client = _HttpClientFactory.CreateClient();
                var response = await client.GetAsync(url);

                if (!response.IsSuccessStatusCode)
                {
                    var errorBody = await response.Content.ReadAsStringAsync();
                    return ApiResponse<IpLookupResult?>.Fail($"Geo API returned error: {response.StatusCode} - {errorBody}");
                }

                var json = await response.Content.ReadAsStringAsync();
                var result = JsonConvert.DeserializeObject<IpLookupResult>(json);


                return ApiResponse<IpLookupResult?>.Succeeded(result, "IP lookup successful.");
            }
            catch (Exception ex)
            {
                return ApiResponse<IpLookupResult?>.Fail($"Unexpected error while performing IP lookup: {ex.Message}");
            }
        }


        public async Task<ApiResponse<BlockedAttempt>> CheckBlockAsync(string ipAddress, string userAgent)
        {
            try
            {
                var lookup = await LookupAsync(ipAddress);

                if (lookup.Data?.Location == null)
                    return ApiResponse<BlockedAttempt>.Fail("Failed to retrieve location data for the given IP.");

                bool isBlocked = _BlockedCountryService.IsBlocked(lookup.Data.Location.Country_Code);

                var newBlockedAttempt = new BlockedAttempt
                {
                    IpAddress = ipAddress,
                    Timestamp = DateTime.UtcNow,
                    CountryCode = lookup.Data.Location.Country_Code,
                    CountryName = lookup.Data.Location.Country_Name,
                    IsBlocked = isBlocked,
                    UserAgent = userAgent
                };

                _BlockedCountryService.LogAttempt(newBlockedAttempt);

                return ApiResponse<BlockedAttempt>.Succeeded(newBlockedAttempt);
            }
            catch (Exception ex)
            {
                return ApiResponse<BlockedAttempt>.Fail($"Error while checking block status: {ex.Message}");
            }
        }



        public ApiResponse<List<BlockedAttempt>> GetBlockedAttempts(int page, int pageSize)
                => ApiResponse<List<BlockedAttempt>>.Succeeded(_BlockedCountryService.GetBlockedAttempts(page, pageSize));

    }
}
