using Newtonsoft.Json;

namespace ZeroBounceSDK
{
    /// <summary>One service or integration found on a domain (domain_detected_services).</summary>
    public class ZBDetectedService
    {
        [JsonProperty("name")] public string Name { get; set; }

        [JsonProperty("key")] public string Key { get; set; }

        [JsonProperty("category")] public string Category { get; set; }

        public override string ToString()
        {
            return "ZBDetectedService{" +
                   "name='" + Name + '\'' +
                   ", key='" + Key + '\'' +
                   ", category='" + Category + '\'' +
                   '}';
        }
    }
}
