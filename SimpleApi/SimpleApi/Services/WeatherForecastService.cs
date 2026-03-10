using SimpleApi.Models;

namespace SimpleApi.Services
{
    public interface IWeatherForecastService
    {
        IEnumerable<WeatherForecast> GetForecasts();
        IEnumerable<WeatherForecast> GetForecasts(int days = 5);
        WeatherForecast? GetForecastById(int id);
        WeatherForecast AddForecast(WeatherForecastCreateDto dto);
        WeatherForecast? UpdateForecast(int id, WeatherForecastCreateDto dto);
        bool DeleteForecast(int id);
    }

    public class WeatherForecastService : IWeatherForecastService
    {
        private static readonly List<WeatherForecast> _forecasts = new();
        private static int _nextId = 1;

        private static readonly string[] Summaries = new[]
        {
            "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
        };

        public IEnumerable<WeatherForecast> GetForecasts()
        {
            return _forecasts;
        }

        public IEnumerable<WeatherForecast> GetForecasts(int days = 5)
        {
            var rng = Random.Shared;

            return Enumerable.Range(1, days).Select(index => new WeatherForecast
            {
                Date = DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
                TemperatureC = rng.Next(-20, 55),
                Summary = Summaries[rng.Next(Summaries.Length)]
            }).ToArray();
        }

        public WeatherForecast? GetForecastById(int id)
        {
            return _forecasts.FirstOrDefault(f => f.Id == id);
        }

        public WeatherForecast AddForecast(WeatherForecastCreateDto dto)
        {
            var forecast = new WeatherForecast
            {
                Id = _nextId++,
                Date = dto.Date,
                TemperatureC = dto.TemperatureC,
                Summary = dto.Summary
            };

            _forecasts.Add(forecast);
            return forecast;
        }

        public WeatherForecast? UpdateForecast(int id, WeatherForecastCreateDto dto)
        {
            var forecast = _forecasts.FirstOrDefault(x => x.Id == id);
            if (forecast == null)
                return null;

            forecast.Date = dto.Date;
            forecast.TemperatureC = dto.TemperatureC;
            forecast.Summary = dto.Summary;

            return forecast;
        }

        public bool DeleteForecast(int id)
        {
            var forecast = _forecasts.FirstOrDefault(x => x.Id == id);
            if (forecast == null)
                return false;

            _forecasts.Remove(forecast);
            return true;
        }
    }
}
