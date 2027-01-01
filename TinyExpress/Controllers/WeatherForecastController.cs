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

        private static readonly List<Owner> Owners = new List<Owner>() { new Owner { Id = 1, Name = "Kiran Bhore", MobileNumber = "9199999998", Email = "kiranbhore12345@gmail.com", Address = "Flat No - 302, ASHMIT MANSION, Mohan Nagar CHS, Baner, Pune 411045" }, new Owner { Id = 2, Name = "Rajnandini Bhore", MobileNumber = "9188888889", Email = "rajnandinibhore12345@gmail.com", Address = "Flat No - 302, ASHMIT MANSION, Mohan Nagar CHS, Baner, Pune 411045" } };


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

        [HttpGet]
        [Route("api/ownerdetails/{id}")]
        public async Task<ActionResult> GetOwnerDetails(int id)
        {
            var owner = Owners.Where(o => o.Id == id).FirstOrDefault();
            if(owner != null)
            {
                return Ok(owner);
            }
            else
            {
                return BadRequest("No Data Found");
            }
        }
    }
}
