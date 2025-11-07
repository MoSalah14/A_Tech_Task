using A_Tech_Task.Models;
using System.Collections.Concurrent;

namespace A_Tech_Task.Interfaces
{
    public interface IBlockedCountryService
    {

        IEnumerable<BlockedCountry> GetAll(string? search = null, int page = 1, int pageSize = 10);

        int GetTotalCount(string? search = null);

        bool AddCountry(string code, string name, int? durationMinutes = null);

        bool RemoveCountry(string code);

        bool IsBlocked(string code);

        void LogAttempt(BlockedAttempt blockedAttempt);

        List<BlockedAttempt> GetBlockedAttempts(int page, int pageSize);
    }
}
