using System.Text.Json.Serialization;

namespace EcommerceAPI.Models
{
     [JsonConverter(typeof(JsonStringEnumConverter))]
        public enum RefundStatus
        {
            Pending = 1,
            Completed = 6,
            Failed = 7
        }
 
}
