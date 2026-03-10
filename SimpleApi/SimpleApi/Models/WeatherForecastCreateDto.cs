namespace SimpleApi.Models
{
    public class WeatherForecastCreateDto
    {
        public DateOnly Date { get; set; }
        public int TemperatureC { get; set; }
        public string Summary { get; set; } = string.Empty;
    }
}
