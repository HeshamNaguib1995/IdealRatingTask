using Newtonsoft.Json;

namespace BusinessLogic.PersonService.DTOs
{
    public class PersonResponse
    {
            [JsonProperty("first name")]
            public string? FirstName { get; set; }

            [JsonProperty("last name")]
            public string ?LastName { get; set; }

            [JsonProperty("telephone code")]
            public string ?TelephoneCode { get; set; }

            [JsonProperty("telephone number")]
            public string ?TelephoneNumber { get; set; }
            public string ?address { get; set; }
            public string ?country { get; set; }
    }
}
