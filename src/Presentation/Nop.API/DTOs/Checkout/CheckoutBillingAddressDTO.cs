using System.Collections.Generic;
using Nop.Web.Framework.Models;
using Nop.Web.Framework.Mvc.ModelBinding;
using Nop.Web.Models.Common;

namespace Nop.API.DTOs.Checkout
{
    public partial record CheckoutBillingAddressDTO : BaseNopModel
    {
        public CheckoutBillingAddressDTO()
        {
            ExistingAddresses = new List<AddressDTO>();
            InvalidExistingAddresses = new List<AddressDTO>();
            BillingNewAddress = new AddressDTO();
        }

        public IList<AddressDTO> ExistingAddresses { get; set; }
        public IList<AddressDTO> InvalidExistingAddresses { get; set; }

        public AddressDTO BillingNewAddress { get; set; }

        public bool ShipToSameAddress { get; set; }
        public bool ShipToSameAddressAllowed { get; set; }

        /// <summary>
        /// Used on one-page checkout page
        /// </summary>
        public bool NewAddressPreselected { get; set; }

        public bool EuVatEnabled { get; set; }
        public bool EuVatEnabledForGuests { get; set; }

        [NopResourceDisplayName("Checkout.VatNumber")]
        public string VatNumber { get; set; }
    }
}