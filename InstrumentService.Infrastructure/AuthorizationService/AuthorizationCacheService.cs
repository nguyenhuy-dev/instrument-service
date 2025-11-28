using InstrumentService.Application.Interfaces.AuthorizationService;
using Microsoft.Extensions.Caching.Memory;
namespace InstrumentService.Infrastructure.AuthorizationService
{
    public class AuthorizationCacheService(IMemoryCache memoryCache) : IAuthorizationCacheService
    {
        private readonly IMemoryCache _memoryCache = memoryCache;

        public void SetPolicy(string policyName, object policy, TimeSpan? timeSpan = null)
        {
            timeSpan ??= TimeSpan.FromHours(5);
            _memoryCache.Set(policyName, policy, timeSpan.Value);
        }

        public bool TryGetPolicy<T>(string policyName, out T policy)
        {
            if (_memoryCache.TryGetValue(policyName, out var cachedObj) && cachedObj is T casted)
            {
                policy = casted;
                return true;
            }

            policy = default!;
            return false;
        }
    }
}
