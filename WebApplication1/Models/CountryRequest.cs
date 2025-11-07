namespace A_Tech_Task.Models
{
    public class CountryRequest
    {
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public int? DurationMinutes { get; set; }
    }
}
