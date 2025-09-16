using MyApi.Models;

namespace MyApi.Repositories
{
    public interface IUnprocessedRequestsRepository
    {
        Task<IEnumerable<newUnprocessedRequests>> GetByIdAsyncu(IEnumerable<int> id);

    }
}
