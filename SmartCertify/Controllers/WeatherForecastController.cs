using Microsoft.AspNetCore.Mvc;
using SmartCertify.Infrastructure;

namespace SmartCertify.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class WeatherForecastController : ControllerBase
    {
        private static readonly string[] Summaries = new[]
        {
            "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
        };

        private readonly ILogger<WeatherForecastController> _logger;
        private readonly SmartCertifyContext smartCertifyContext;

        public WeatherForecastController(ILogger<WeatherForecastController> logger, SmartCertifyContext smartCertifyContext)
        {
            _logger = logger;
            this.smartCertifyContext = smartCertifyContext;
        }

        [HttpGet(Name = "GetWeatherForecast")]
        public IActionResult Get()
        {
            var model = smartCertifyContext.UserProfiles.ToList();
            return Ok(model);
        }
    }
}
