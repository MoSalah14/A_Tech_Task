using A_Tech_Task.Interfaces;
using A_Tech_Task.Models;
using System.Collections.Concurrent;

namespace A_Tech_Task.Services
{
    public class BlockedCountryService : IBlockedCountryService
    {

        private readonly ConcurrentDictionary<string, BlockedCountry> _BlockedCountries = new();
        private readonly List<BlockedAttempt> BlockedAttempts = new();


        public IEnumerable<BlockedCountry> GetAll(string? search = null, int page = 1, int pageSize = 10)
        {
            IEnumerable<BlockedCountry> query = _BlockedCountries.Values;

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(c =>
                    c.Code.Contains(search, StringComparison.CurrentCultureIgnoreCase) ||
                    c.Name.Contains(search, StringComparison.CurrentCultureIgnoreCase));
            }

            return query
                .OrderBy(c => c.Code)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();
        }

        public int GetTotalCount(string? search = null)
        {
            var query = _BlockedCountries.Values.AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                search = search.ToLower();
                query = query.Where(c =>
                    c.Code.Contains(search, StringComparison.CurrentCultureIgnoreCase) ||
                    c.Name.Contains(search, StringComparison.CurrentCultureIgnoreCase));
            }

            return query.Count();
        }

        public bool AddCountry(string code, string name, int? durationMinutes = null)
        {
            code = code.ToUpper();

            var country = new BlockedCountry
            {
                Code = code,
                Name = name,
                AddedAt = DateTime.UtcNow,
                ExpireAt = durationMinutes.HasValue ? DateTime.UtcNow.AddMinutes(durationMinutes.Value) : null
            };

            return _BlockedCountries.TryAdd(code, country);
        }

        public bool RemoveCountry(string code)
        {
            code = code.ToUpper();
            return _BlockedCountries.TryRemove(code, out _);
        }

        public bool IsBlocked(string code)
        {
            return _BlockedCountries.ContainsKey(code.ToUpper());
        }

        public void LogAttempt(BlockedAttempt blockedAttempt)
        {
            BlockedAttempts.Add(blockedAttempt);
        }

        public List<BlockedAttempt> GetBlockedAttempts(int page, int pageSize)
        {
            return BlockedAttempts.OrderByDescending(x => x.Timestamp)
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize).ToList();
        }

        public bool AddTemporalBlock(string code, string name, int durationMinutes)
        {
            code = code.ToUpper();

            if (_BlockedCountries.ContainsKey(code))
                return false;

            var country = new BlockedCountry
            {
                Code = code,
                Name = name,
                AddedAt = DateTime.UtcNow,
                ExpireAt = DateTime.UtcNow.AddMinutes(durationMinutes)
            };

            return _BlockedCountries.TryAdd(code, country);
        }

    }
}
