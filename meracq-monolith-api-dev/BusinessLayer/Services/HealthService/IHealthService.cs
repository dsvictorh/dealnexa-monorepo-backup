using BusinessLayer.Results;

namespace BusinessLayer.Services
{
    public interface IHealthService
    {
        Task<HealthResult> CheckHealthAsync();
    }
}
