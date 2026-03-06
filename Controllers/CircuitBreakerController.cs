using CircuitBreaker.Services;
using Microsoft.AspNetCore.Mvc;

namespace CircuitBreaker.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class CircuitBreakerController : ControllerBase
    {
        private readonly ExternalApiService _service;

        private readonly ILogger<CircuitBreakerController> _logger;

        public CircuitBreakerController(ILogger<CircuitBreakerController> logger, ExternalApiService service)
        {
            _logger = logger;
            _service = service;
        }


        [HttpGet(Name = "GetCircuitBreaker")]
        public async Task<IActionResult> Get()
        {
            try
            {
                var data = await _service.GetDataAsync();
                return Ok(data);
            }
            catch (Polly.CircuitBreaker.BrokenCircuitException)
            {
                return StatusCode(503, "Service is down (Circuit is Open). Wait 30 seconds.");
            }
        }
    }
}
