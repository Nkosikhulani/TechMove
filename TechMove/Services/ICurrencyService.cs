using System.Threading.Tasks;

namespace TechMove.Services
{
    public interface ICurrencyService
    {
        Task<decimal> GetLiveUsdToZarRateAsync();
    }
}