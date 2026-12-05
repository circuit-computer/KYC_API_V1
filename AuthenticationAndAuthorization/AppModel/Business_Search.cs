using Newtonsoft.Json;
using Swashbuckle.AspNetCore.Annotations;

namespace AuthenticationAndAuthorization.AppModel
{
    public class Business_Search
    {

        public string name { get; set; }
        public List<string> datasets { get; set; }
        public int threshold { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]

        public List<string>? countries { get; set; }
   
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]

        public bool? countryRequired { get; set; }
 
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]

        public string? matching { get; set; }


    }
}
