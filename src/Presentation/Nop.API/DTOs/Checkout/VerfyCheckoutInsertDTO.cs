namespace Nop.API.DTOs.Checkout
{
    public class PayCartDTO
    {
        public int AddressId { get; set; }
        public int ShippingId { get; set; }
        public int PaymentMethodId { get; set; }
    }
}

