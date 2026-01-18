using System.Text.Json.Serialization;

namespace EcommerceAPI.Models
{// Enum to represent the status of an order
 // The JsonStringEnumConverter ensures that enums are serialized as their string names
 // instead of integer values, enhancing readability.

    [JsonConverter(typeof(JsonStringEnumConverter))]
        public enum OrderStatus
        {
            Pending = 1,
            Processing = 2,
            Shipped = 3,
            Delivered = 4,
            Canceled = 5,
            Completed = 6,
            Failed = 7,
            Approved =8 ,
            Rejected =9 ,
            Refunded = 10
    }
    
}
