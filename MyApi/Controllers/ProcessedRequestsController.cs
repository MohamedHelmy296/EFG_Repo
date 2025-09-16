using Microsoft.AspNetCore.Mvc;
using MyApi.Repositories;

namespace MyApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProcessedRequestsController : ControllerBase
    {
        private readonly IProcessedRequestsRepository _repo;

        public ProcessedRequestsController(IProcessedRequestsRepository repo)
        {
            _repo = repo;
        }
        
        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var r = await _repo.GetByIdAsync(id);
            if (r == null) return NotFound();
            return Ok(r);
        }

    }
}
