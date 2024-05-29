using Nop.Core.Domain.Common;
using Nop.Core.Domain.Payments;
using Nop.Core.Domain.Shipping;

namespace Nop.API.DTOs.Checkout
{
    public class CheckoutInfoDTO
    {
        //public CheckoutInfoDTO(IList<Address> addresses, IList<ShippingMethod> shippingMethods, IList<PaymentMethod> paymentMethods)
        //{
        //    Addresses = addresses;
        //    ShippingMethods = shippingMethods;
        //    PaymentMethods = paymentMethods;
        //}

        public bool isClose { get; set; }
        public IList<Address> Addresses { get; set; }
        public IList<ShippingMethod> ShippingMethods { get; set; }
        public IList<PaymentMethod> PaymentMethods { get; set; }
    }
}
