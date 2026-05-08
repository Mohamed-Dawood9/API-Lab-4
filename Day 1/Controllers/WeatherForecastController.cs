using Day_1.Filters;
using Microsoft.AspNetCore.Mvc;

namespace Day_1.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class WeatherForecastController : ControllerBase
    {
        private static readonly string[] Summaries =
        [
            "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
        ];

        [HttpGet(Name = "GetWeatherForecast")]
        public IEnumerable<WeatherForecast> Get()
        {
            return Enumerable.Range(1, 5).Select(index => new WeatherForecast
            {
                Date = DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
                TemperatureC = Random.Shared.Next(-20, 55),
                Summary = Summaries[Random.Shared.Next(Summaries.Length)]
            })
            .ToArray();
        }
        [Route("~/testException")]
        [HttpGet]
        [ExceptionHandleFilter]
        public IActionResult TestException()
        {
            throw new Exception("This is a test exception.");
        }
        [Route("~/testResultFilter")]
        [HttpGet]
        [ResultFilter]
        public IActionResult TestResultFilter()
        {
            return Ok("This is a test result filter.");
        }
    }
}
