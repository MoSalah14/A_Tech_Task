

using A_Tech_Task.Interfaces;

namespace BlockedCountriesAPI.Services
{
    public class TemporalBlockCleaner : BackgroundService
    {
        private readonly IBlockedCountryService _BlockedService;

        public TemporalBlockCleaner(IBlockedCountryService blockedService)
        {
            _BlockedService = blockedService;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                var now = DateTime.UtcNow;
                var expiredCountries = _BlockedService.GetAll()
                    .Where(c => c.ExpireAt.HasValue && c.ExpireAt.Value <= now)
                    .ToList();

                foreach (var country in expiredCountries)
                {
                    _BlockedService.RemoveCountry(country.Code);
                }
                Console.WriteLine("hello");
                await Task.Delay(TimeSpan.FromSeconds(15), stoppingToken);
            }
        }
    }
}

