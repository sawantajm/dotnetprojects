using FilterImplemetation_using_dont_Api.Filter;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace FilterImplemetation_using_dont_Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class WeatherController_with_Filter : ControllerBase
    {
  
       
       
            // GET api/weather/forecast/{city}
            // Apply caching resource filter to this action to cache responses per city
            [HttpGet("forecast/{city}")]
            [ServiceFilter(typeof(WeatherCacheResourceFilter))]
            public IActionResult GetWeatherForecast(string city)
            {
                // Simulate fetching weather data with randomized temperature and current timestamp
                var weatherData = new
                {
                    TemperatureC = new Random().Next(-10, 40),
                    Condition = "Sunny",
                    Timestamp = DateTime.UtcNow
                };
                // Wrap the weather data with the city key, converting city name to lowercase for consistency
                var response = new
                {
                    City = city.ToUpper(),
                    Data = weatherData
                };
                // Return HTTP 200 OK with the response JSON object
                return Ok(response);
            }
            // GET api/weather/limited-forecast/{city}
            // Apply rate limiting filter and caching filter to this action, in that order
            // Rate limiting will reject excessive requests before caching logic is invoked
            [HttpGet("limited-forecast/{city}")]
            
            [ServiceFilter(typeof(WeatherCacheResourceFilter))]
            public IActionResult GetLimitedWeatherForecast(string city)
            {
                // Simulate fetching weather data with randomized temperature and current timestamp
                var weatherData = new
                {
                    TemperatureC = new Random().Next(-10, 40),
                    Condition = "Cloudy",
                    Timestamp = DateTime.UtcNow
                };
                // Wrap the weather data with the city key, converting city name to lowercase
                var response = new
                {
                    City = city.ToLower(),
                    Data = weatherData
                };
                // Return HTTP 200 OK with the response JSON object
                return Ok(response);
            }
            // GET api/weather/open/{city}
            // This action only has API key validation from the controller level, no caching or rate limiting
            [HttpGet("open/{city}")]
            public IActionResult GetOpenWeather(string city)
            {
                // Simulate fetching weather data with randomized temperature and current timestamp
                var weatherData = new
                {
                    TemperatureC = new Random().Next(-10, 40),
                    Condition = "Partly Cloudy",
                    Timestamp = DateTime.UtcNow
                };
                // Wrap the weather data with the city key, converting city name to lowercase
                var response = new
                {
                    City = city.ToLower(),
                    Data = weatherData
                };
                // Return HTTP 200 OK with the response JSON object
                return Ok(response);
            }
        
    }
}
