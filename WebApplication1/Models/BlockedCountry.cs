namespace A_Tech_Task.Models
{
    public class BlockedCountry
    {
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public DateTime AddedAt { get; set; } = DateTime.UtcNow;
        public DateTime? ExpireAt { get; set; }

    }
}
