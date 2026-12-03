using System.Collections.Generic;
using Newtonsoft.Json;

namespace ZeroBounceSDK
{
    /// <summary>
    /// The services and integrations detected on a domain. Returned by Validate
    /// with domain_info set; both lists are empty when none were found.
    /// </summary>
    public class ZBDomainDetectedServices
    {
        [JsonProperty("integrations")] public List<ZBDetectedService> Integrations { get; set; }

        [JsonProperty("services")] public List<ZBDetectedService> Services { get; set; }

        public override string ToString()
        {
            return "ZBDomainDetectedServices{" +
                   "integrations=" + ZBValidateBatchResponse.ListText(Integrations) +
                   ", services=" + ZBValidateBatchResponse.ListText(Services) +
                   '}';
        }
    }
}
