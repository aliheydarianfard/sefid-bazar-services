namespace Nop.API.DTOs.Payment
{
    public class VerifyPaymentDTO
    {
        public int OrderId { get; set; }
        public string Authority { get; set; }
    }
}
