namespace A_Tech_Task.Models
{
    public class BlockedAttempt
    {
        public string IpAddress { get; set; }
        public DateTime Timestamp { get; set; }
        public string CountryCode { get; set; }
        public bool IsBlocked { get; set; }
        public string UserAgent { get; set; }
        public string CountryName{ get; set; }
    }
}
