namespace Nop.API.DTOs.Customer
{
    public class CustomerAddressRegisteDTO
    {
        public int? Id { get; set; }
        public string? Title { get; set; }
        public decimal Lat { get; set; }
        public decimal Lng { get; set; }
        public string Address { get; set; }
    }
    public class CustomerAddressDTO
    {
        public int Id { get; set; }
        public string City { get; set; }
        public string Address { get; set; }
        public string PhoneNumber { get; set; }
        public string Title { get; set; }
        public decimal Lat { get; set; }
        public decimal Lng { get; set; }

    }
}
