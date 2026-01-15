using Auth0.ManagementApi;

namespace Auth.Agents
{
    public interface IManagementApiClientAgent
    {
        public Task<ManagementApiClient> Client { get; }
    }
}
