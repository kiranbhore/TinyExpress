using Microsoft.AspNetCore.Mvc;
using System.Xml.Linq;
using TinyExpress.Models;

namespace TinyExpress.Controllers
{
    [ApiController]
    public class WeatherForecastController : ControllerBase
    {
        private static readonly string[] Summaries =
        [
            "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
        ];

        [HttpGet("api/GetWeatherForecast")]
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

        [HttpGet("api/ownerdetails")]
        public async Task<ActionResult> GetOwnerDetails()
        {
            var owner = new Owner()
            {
                Name = "Kiran And Rajnandini",
                MobileNumber = "9199999999",
                Email = "kiranbhore1234@gmail.com",
                Address = "Flat No - 302, ASHMIT MANSION, Mohan Nagar CHS, Baner, Pune 411045"

            };
            return Ok(owner);
        }
    }
}
