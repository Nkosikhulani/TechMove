using System.Threading.Tasks;
using TechMove.Models;

namespace TechMove.Services
{
    public interface IServiceRequestService
    {
        Task<Contract?> GetContractByIdAsync(int contractId); // Add this
        Task ProcessAndSaveRequestAsync(ServiceRequestCreateModel vm, Contract contract);
    }
}