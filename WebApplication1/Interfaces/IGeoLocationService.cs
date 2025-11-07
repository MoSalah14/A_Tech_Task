using A_Tech_Task.Models;
using System.Collections.Concurrent;

namespace A_Tech_Task.Interfaces
{
    public interface IGeoLocationService
    {
        Task<ApiResponse<IpLookupResult?>> LookupAsync(string ipAddress);
        Task<ApiResponse<BlockedAttempt>> CheckBlockAsync(string ipAddress, string userAgent);
        ApiResponse<List<BlockedAttempt>> GetBlockedAttempts(int page, int pageSize);
    }
}
