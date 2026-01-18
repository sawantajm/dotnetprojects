namespace EcommerceAPI.DTOs.AddressDTOs
{
    public class AddressResponseDTO
    {
        public int Id { get; set; }
        public int CutomerId { get; set; }
        public string AddressLine1 { get; set; }
        public string AddressLine2 { get; set; }
        public string City { get; set; }
        public string state { get; set; }
        public string PostalCode { get; set; }=string.Empty;
        public string Country { get; set; } = string.Empty;

    }
}
