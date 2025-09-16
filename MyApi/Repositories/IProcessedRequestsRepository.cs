using MyApi.Models;
using System.Threading.Tasks;

namespace MyApi.Repositories
{
    public interface IProcessedRequestsRepository
    {
        Task<newProcessedRequests?> GetByIdAsync(int id);
    }
}
