using System.Net;
using DocumentFormat.OpenXml.EMMA;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Nop.API.DTOs.Checkout;
using Nop.Core;
using Nop.Core.Caching;
using Nop.Core.Domain.Affiliates;
using Nop.Core.Domain.Catalog;
using Nop.Core.Domain.Common;
using Nop.Core.Domain.Customers;
using Nop.Core.Domain.Media;
using Nop.Core.Domain.Orders;
using Nop.Core.Domain.Payments;
using Nop.Core.Domain.Shipping;
using Nop.Core.Domain.Stores;
using Nop.Core.Domain.Tax;
using Nop.Core.Domain.Vendors;
using Nop.Services.Catalog;
using Nop.Services.Common;
using Nop.Services.Customers;
using Nop.Services.Directory;
using Nop.Services.Discounts;
using Nop.Services.Localization;
using Nop.Services.Logging;
using Nop.Services.Media;
using Nop.Services.Orders;
using Nop.Services.Payments;
using Nop.Services.Security;
using Nop.Services.Seo;
using Nop.Services.Shipping;
using Nop.Services.Sms;
using Nop.Services.Tax;
using Nop.Services.Vendors;
using Nop.API.DTOs.ShoppingCart;
using Nop.Services.IPG;
using Nop.Services.Shipping.Online;
using Nop.Data;
using Nop.Core.Domain.Configuration;

namespace Nop.API.Controllers
{
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    [ApiController]
    [Authorize]
    public class CheckoutController : ControllerBase
    {
        #region Fields
        private readonly ICustomerService _customerService;
        private readonly ICurrentCustomer _currentCustomer;
        private readonly IShippingService _shippingService;
        private readonly IStoreContext _storeContext;
        private readonly IShoppingCartService _shoppingCartService;
        private readonly IPaymentMethodService _paymentMethodService;
        private readonly TaxSettings _taxSettings;
        private readonly IWorkContext _workContext;
        private readonly IOrderTotalCalculationService _orderTotalCalculationService;
        private readonly ICurrencyService _currencyService;
        private readonly IPriceFormatter _priceFormatter;
        private readonly IOrderService _orderService;
        private readonly IProductService _productService;
        private readonly ITaxService _taxService;
        private readonly ISmsService _smsService;
        public readonly IIPGService _IPGService;
        private readonly IAddressService _addressService;
        private readonly IOnlineShippingsService _onlineShippingsService;
        private readonly IRepository<Setting> _settingRepository;


        public CheckoutController(ICustomerService customerService, ICurrentCustomer currentCustomer,
            IShippingService shippingService, IStoreContext storeContext, IShoppingCartService shoppingCartService,
            IPaymentMethodService paymentMethodService, TaxSettings taxSettings, IWorkContext workContext,
            IOrderTotalCalculationService orderTotalCalculationService, ICurrencyService currencyService,
            IPriceFormatter priceFormatter, IOrderService orderService, IProductService productService,
            ITaxService taxService, ISmsService smsService, IIPGService iPGService, IOnlineShippingsService onlineShippingsService, 
            IAddressService addressService, IRepository<Setting> settingRepository)
        {
            _customerService = customerService;
            _currentCustomer = currentCustomer;
            _shippingService = shippingService;
            _storeContext = storeContext;
            _shoppingCartService = shoppingCartService;
            _paymentMethodService = paymentMethodService;
            _taxSettings = taxSettings;
            _workContext = workContext;
            _orderTotalCalculationService = orderTotalCalculationService;
            _currencyService = currencyService;
            _priceFormatter = priceFormatter;
            _orderService = orderService;
            _productService = productService;
            _taxService = taxService;
            _smsService = smsService;
            _IPGService = iPGService;
            _onlineShippingsService = onlineShippingsService;
            _addressService = addressService;
            _settingRepository = settingRepository;
        }









        #endregion

        [HttpGet("GetCheckoutInfo")]
        [MapToApiVersion("1.0")]
        public async Task<IActionResult> GetCheckoutInfo()
        {
            var storeclosed = _settingRepository.Table.Where(p => p.Name == "storeinformationsettings.storeclosed").FirstOrDefault();
            var customer = await _customerService.GetCustomerByGuidAsync(new Guid(_currentCustomer.Guid));
            var addresses = await _customerService.GetAddressesByCustomerIdAsync(customer.Id);
            var shippingMethods = await _shippingService.GetAllShippingMethodsAsync();
            var paymentMethods = await _paymentMethodService.GetMethods();



            return Ok(new ResponseBase<CheckoutInfoDTO>
            {
                Data = new CheckoutInfoDTO()
                {
                    isClose= storeclosed != null ? Convert.ToBoolean(storeclosed.Value) :false,
                    Addresses = addresses,
                    PaymentMethods = paymentMethods,
                    ShippingMethods = shippingMethods,
                },
                Code = System.Net.HttpStatusCode.OK,
                Succeeded = true
            });
            ;
        }
        [HttpPost("CreateOrder")]
        [MapToApiVersion("1.0")]
        public async Task<IActionResult> PayCart(PayCartDTO payCartDTO)
        {

            var store = await _storeContext.GetCurrentStoreAsync();
            var customer = await _customerService.GetCustomerByGuidAsync(new Guid(_currentCustomer.Guid));
            var cart = await _shoppingCartService.GetShoppingCartAsync(customer, ShoppingCartType.ShoppingCart, store.Id);
            var payment = await _paymentMethodService.GetPaymentMethodByIdAsync(payCartDTO.PaymentMethodId);
            var shipping = await _shippingService.GetShippingMethodByIdAsync(payCartDTO.ShippingId);
            var address = await _addressService.GetAddressByIdAsync(payCartDTO.AddressId);

            if (cart.Any())
            {
                var subTotalIncludingTax = await _workContext.GetTaxDisplayTypeAsync() == TaxDisplayType.IncludingTax && !_taxSettings.ForceTaxExclusionFromOrderSubtotal;
                var (orderSubTotalDiscountAmountBase, _, subTotalWithoutDiscountBase, _, _) = await _orderTotalCalculationService.GetShoppingCartSubTotalAsync(cart, subTotalIncludingTax);
                var subtotalBase = subTotalWithoutDiscountBase;
                var currentCurrency = await _workContext.GetWorkingCurrencyAsync();
                var subtotal = await _currencyService.ConvertFromPrimaryStoreCurrencyAsync(subtotalBase, currentCurrency);
                var currentLanguage = await _workContext.GetWorkingLanguageAsync();
                var SubTotal = await _priceFormatter.FormatPriceAsync(subtotal, true, currentCurrency, currentLanguage.Id, subTotalIncludingTax);
                if (orderSubTotalDiscountAmountBase > decimal.Zero)
                {
                    var orderSubTotalDiscountAmount = await _currencyService.ConvertFromPrimaryStoreCurrencyAsync(orderSubTotalDiscountAmountBase, currentCurrency);
                    var SubTotalDiscount = await _priceFormatter.FormatPriceAsync(-orderSubTotalDiscountAmount, true, currentCurrency, currentLanguage.Id, subTotalIncludingTax);
                }
                var (shoppingCartTaxBase, taxRates) = await _orderTotalCalculationService.GetTaxTotalAsync(cart);
                var shoppingCartTax = await _currencyService.ConvertFromPrimaryStoreCurrencyAsync(shoppingCartTaxBase, currentCurrency);

                var model = new OnlineRideRequestDTO
                {
                    DestinationLat = address.Lat,
                    DestinationLng = address.Lng
                };

                var shippingCost = await _onlineShippingsService.CalculatePrice(model);
                //Convert to iRT
                decimal shippingAdditionalCost = Convert.ToDecimal(shippingCost.Price /= 10);
                var order = new Order
                {
                    BillingAddressId = payCartDTO.AddressId,
                    ShippingAddressId = payCartDTO.AddressId,
                    CustomOrderNumber = string.Empty,
                    CustomerId = customer.Id,
                    OrderGuid = Guid.NewGuid(),
                    StoreId = store.Id,
                    PickupInStore = false,
                    OrderStatusId = (int)OrderStatus.Pending,
                    ShippingStatusId = (int)OrderStatus.Processing,
                    PaymentStatusId = (int)PaymentStatus.Pending,
                    OrderStatus = OrderStatus.Pending,
                    CurrencyRate = 1,
                    CustomerTaxDisplayTypeId = 10,
                    OrderSubtotalInclTax = subtotal + shoppingCartTax,
                    OrderSubtotalExclTax = subtotal,
                    OrderSubTotalDiscountInclTax = subtotal + shoppingCartTax,
                    OrderSubTotalDiscountExclTax = subtotal,
                    OrderShippingInclTax = shippingAdditionalCost,
                    OrderShippingExclTax = shippingAdditionalCost,
                    PaymentMethodAdditionalFeeInclTax = payment.AdditionalFee,
                    PaymentMethodAdditionalFeeExclTax = payment.AdditionalFee,
                    OrderTax = decimal.Zero,
                    OrderDiscount = decimal.Zero,
                    OrderTotal = subtotal + shoppingCartTax + payment.AdditionalFee + shippingAdditionalCost,
                    RefundedAmount = decimal.Zero,
                    CustomerLanguageId = currentLanguage.Id,
                    AffiliateId = 0,
                    AllowStoringCreditCardNumber = false,
                    PaymentMethodSystemName = payment.Name,
                    ShippingMethod = shipping.Name,
                    SentNotification = false,
                    CreatedOnUtc = DateTime.UtcNow
                };
                await _orderService.InsertOrderAsync(order);


                var items = new List<CartItemModel>();

                foreach (var sci in cart)
                {
                    var cartItemModel = await PrepareShoppingCartItemModelAsync(cart, sci);
                    items.Add(cartItemModel);
                }

                foreach (var item in items)
                {
                    var orderItem = new OrderItem
                    {
                        OrderId = order.Id,
                        ProductId = item.ProductId,
                        OrderItemGuid = Guid.NewGuid(),
                        Quantity = item.Quantity,
                        UnitPriceExclTax = item.UnitPrice,
                        UnitPriceInclTax = item.UnitPrice,
                        PriceInclTax = item.UnitPrice * item.Quantity,
                        PriceExclTax = item.UnitPrice * item.Quantity,
                        DiscountAmountExclTax = item.Discount,
                        DiscountAmountInclTax = item.Discount,
                        OriginalProductCost = decimal.Zero,
                        DownloadCount = 0,
                        IsDownloadActivated = false,

                    };

                    ///TODO:remove card item with Ids
                    await _orderService.InsertOrderItemAsync(orderItem);

                    if (!payment.IsGateWay)
                    {
                        await _shoppingCartService.DeleteShoppingCartItemAsync(item.Id);
                    }

                    await _productService.DecreaseQuantity(orderItem.ProductId, orderItem.Quantity);
                    order.CustomOrderNumber = order.Id.ToString();
                    await _orderService.UpdateOrderAsync(order);
                }
                var paymentUrl = "";
                if (payment.IsGateWay)
                {
                    paymentUrl = await _IPGService.GetPaymentUrl(order);
                }
                else
                {
                    await _smsService.SendOrderNotificationToAdmin(order.Id);
                    await _smsService.SendOrderNotificationToCustomer(order.Id);
                }

                return Ok(new ResponseBase<RegisterCheckoutDto>
                {
                    Data = new RegisterCheckoutDto
                    {
                        OrderId = order.Id,
                        IsGateWay = payment.IsGateWay,
                        PaymentUrl = paymentUrl

                    },
                    Succeeded = false,
                    Code = HttpStatusCode.OK,

                });
            }
            else
            {

                return BadRequest(new ResponseBase<int>
                {

                    Succeeded = false,
                    Code = HttpStatusCode.NotFound,
                    Message = "سبد خرید شما خالی است!"
                });
            }



        }
        #region utitilites
        private async Task<CartItemModel> PrepareShoppingCartItemModelAsync(IList<ShoppingCartItem> cart, ShoppingCartItem sci)
        {
            if (cart == null)
                throw new ArgumentNullException(nameof(cart));

            if (sci == null)
                throw new ArgumentNullException(nameof(sci));


            var product = await _productService.GetProductByIdAsync(sci.ProductId);

            var cartItemModel = new CartItemModel
            {
                Id = sci.Id,
                ProductId = sci.ProductId,
                Quantity = sci.Quantity,
            };


            var currentCurrency = await _workContext.GetWorkingCurrencyAsync();
            var (shoppingCartUnitPriceWithDiscountBase, _) = await _taxService.GetProductPriceAsync(product, (await _shoppingCartService.GetUnitPriceAsync(sci, true)).unitPrice);
            var shoppingCartUnitPriceWithDiscount = await _currencyService.ConvertFromPrimaryStoreCurrencyAsync(shoppingCartUnitPriceWithDiscountBase, currentCurrency);
            cartItemModel.UnitPrice = shoppingCartUnitPriceWithDiscount;


            var (subTotal, shoppingCartItemDiscountBase, _, maximumDiscountQty) = await _shoppingCartService.GetSubTotalAsync(sci, true);
            if (shoppingCartItemDiscountBase > decimal.Zero)
            {
                (shoppingCartItemDiscountBase, _) = await _taxService.GetProductPriceAsync(product, shoppingCartItemDiscountBase);
                if (shoppingCartItemDiscountBase > decimal.Zero)
                {
                    var shoppingCartItemDiscount = await _currencyService.ConvertFromPrimaryStoreCurrencyAsync(shoppingCartItemDiscountBase, currentCurrency);
                    cartItemModel.Discount = shoppingCartItemDiscount;

                }
            }

            return cartItemModel;
        }
        #endregion
    }
    public class CartItemModel
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal Discount { get; set; }
    }
}
