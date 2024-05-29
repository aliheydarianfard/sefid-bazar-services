namespace Nop.API.DTOs.Checkout
{
    public class RegisterCheckoutDto
    {
        public int OrderId { get; set; }
        public bool IsGateWay{ get; set; }
        public string PaymentUrl { get; set; }
    }
}
