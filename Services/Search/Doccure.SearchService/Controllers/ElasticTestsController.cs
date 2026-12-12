using Microsoft.AspNetCore.Authorization;
using Elastic.Clients.Elasticsearch;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Doccure.SearchService.Controllers
{
    [Authorize(Policy = "AdminOnly")]
    [Route("api/[controller]")]
    [ApiController]
    public class ElasticTestsController(ElasticsearchClient _client) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> Test()
        {
            var response = await _client.PingAsync();

            if (response.IsValidResponse)
            {
                return Ok("Elasticsearch bağlantısı başarılı.");
            }

            return BadRequest("Elasticsearch bağlantısı başarısız.");
        }
    }
}
