namespace InstrumentService.Application.Interfaces.AuthorizationService
{
    public interface IAuthorizationCacheService
    {
        void SetPolicy(string policyName, object policy, TimeSpan? timeSpan = null);

        bool TryGetPolicy<T>(string policyName, out T policy);
    }
}
