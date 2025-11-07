using Newtonsoft.Json;

namespace A_Tech_Task.Models
{
    public class IpLookupResult
    {
        public string Ip { get; set; }
        public Location Location { get; set; }
    }

    public class Location
    {
        [JsonProperty("country_code2")]
        public string Country_Code { get; set; }
        public string Country_Name { get; set; }
        public string Country_Name_Official { get; set; }
        public string Country_Capital { get; set; }
    }

}
