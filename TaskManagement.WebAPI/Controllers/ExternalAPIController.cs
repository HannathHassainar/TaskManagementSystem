using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TaskManagement.Services.Interfaces;

namespace TaskManagement.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ExternalAPIController : ControllerBase
    {
        private readonly IExternalAPIService _externalApiService;

        public ExternalAPIController(IExternalAPIService externalApiService)
        {
            _externalApiService = externalApiService;
        }

        [HttpGet]
        public async Task<IActionResult> GetSampleData()
        {
            var result = await _externalApiService.GetSampleDataAsync();
            return Ok(result);
        }
    }
}
