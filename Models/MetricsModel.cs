using System.ComponentModel.DataAnnotations;

namespace MetricSystem.Models
{
    public class MetricsModel
    {
        [Required(ErrorMessage = "Please enter the Fahrenheit.")]
        public decimal? Fahrenheit { get; set; }

        public decimal? Celsius { get; private set; }

        public decimal? CalculateCelsius()
        {
            Celsius = Fahrenheit.HasValue
                ? (Fahrenheit.Value - 32) * 5 / 9
                : (decimal?)null;
            return Celsius;
        }
    }
}
