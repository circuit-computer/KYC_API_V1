using Newtonsoft.Json;
using Swashbuckle.AspNetCore.Annotations;

namespace LiveExController.API.APIMODELS
{
    public class Individual_Search
    {


        public string name { get; set; }
        public List<string> datasets { get; set; }
        public int threshold { get; set; }




        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]

        public List<string>? countries { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]

        public string? dob { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string? dobMatching { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string? gender { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]

        public bool? dobRequired { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public bool? countryRequired { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string? matching { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public List<string>? pepTiers { get; set; }

    }
}
