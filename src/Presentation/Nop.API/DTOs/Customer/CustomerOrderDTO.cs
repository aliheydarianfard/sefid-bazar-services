namespace Nop.API.DTOs.Customer
{
    public class CustomerOrderDTO
    {
        public int Id { get; set; }
        public string Status { get; set; }
        public int StatusId { get; set; }
        public DateTime OrderDate{ get; set; }
        public decimal TotalPrice { get; set; }
    }
}
