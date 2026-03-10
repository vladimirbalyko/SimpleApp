using Microsoft.AspNetCore.Mvc;
using SimpleApi.Models;
using SimpleApi.Services;

namespace SimpleApi.Controllers
{
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")] // Version v1
    public class WeatherForecastController : ControllerBase
    {
        private readonly IWeatherForecastService _weatherService;
        public WeatherForecastController(IWeatherForecastService weatherService)
        {
            _weatherService = weatherService;
        }

        [HttpGet(Name = "GetWeatherForecast")]
        public IActionResult Get()
        {
            var forecasts = _weatherService.GetForecasts();
            return Ok(forecasts);
        }

        [HttpGet("{id:int}", Name = "GetWeatherForecastById")]
        public ActionResult<WeatherForecast> GetById(int id)
        {
            var forecast = _weatherService.GetForecastById(id);
            if (forecast == null)
                return NotFound(); // 404 если нет

            return Ok(forecast); // 200 + объект
        }

        [HttpPost(Name = "CreateWeatherForecast")]
        public ActionResult<WeatherForecast> Post([FromBody] WeatherForecastCreateDto dto)
        {
            var forecast = _weatherService.AddForecast(dto);

            return CreatedAtAction(nameof(Get), new { version = "1.0" }, forecast);
        }

        [HttpPut("{id:int}", Name = "UpdateWeatherForecast")]
        public ActionResult<WeatherForecast> Put(int id, [FromBody] WeatherForecastCreateDto dto)
        {
            var updated = _weatherService.UpdateForecast(id, dto);

            if (updated == null)
                return NotFound(); // 404, если объекта нет

            return Ok(updated); // 200 OK с обновлённым объектом
        }

        [HttpDelete("{id:int}", Name = "DeleteWeatherForecast")]
        public IActionResult Delete(int id)
        {
            var deleted = _weatherService.DeleteForecast(id);

            if (!deleted)
                return NotFound();

            return NoContent(); // 204

        }
    }
}
