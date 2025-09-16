using Microsoft.AspNetCore.Mvc;
using MyApi.Repositories;

namespace MyApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UnprocessedRequestsController : ControllerBase
    {
        public readonly IUnprocessedRequestsRepository _repo;
        public UnprocessedRequestsController(IUnprocessedRequestsRepository repo)
        {
            _repo = repo;
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Getx(string id)
        {
            var idList = id.Split(',').Select(int.Parse).ToList();

            var results = await _repo.GetByIdAsyncu(idList);

            if (results == null || !results.Any())
                return NotFound();

            return Ok(results);
        }

    }
}


