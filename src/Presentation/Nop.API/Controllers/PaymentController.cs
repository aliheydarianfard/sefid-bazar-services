using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Nop.API.DTOs.Payment;
using Nop.Core;
using Nop.Core.Domain.Orders;
using Nop.Services.Catalog;
using Nop.Services.Customers;
using Nop.Services.Directory;
using Nop.Services.IPG;
using Nop.Services.Orders;
using Nop.Services.Sms;
using Nop.Services.Tax;

namespace Nop.API.Controllers
{
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    [ApiController]
    [Authorize]

    public class PaymentController : ControllerBase
    {
        #region Fileds
        private readonly IIPGService _iPGService;
        private readonly ISmsService _smsService;
        private readonly IOrderService _orderService;
        private readonly IProductService _productService;
        private readonly IShoppingCartService _shoppingCartService;
        private readonly IStoreContext _storeContext;
        private readonly ICurrentCustomer _currentCustomer;
        private readonly ICustomerService _customerService;
        private readonly IWorkContext _workContext;
        private readonly ITaxService _taxService;
        private readonly ICurrencyService _currencyService;
        public PaymentController(IIPGService iPGService, ISmsService smsService, IOrderService orderService, IProductService productService, IShoppingCartService shoppingCartService, IStoreContext storeContext, ICurrentCustomer currentCustomer, ICustomerService customerService, IWorkContext workContext, ITaxService taxService, ICurrencyService currencyService)
        {
            _iPGService = iPGService;
            _smsService = smsService;
            _orderService = orderService;
            _productService = productService;
            _shoppingCartService = shoppingCartService;
            _storeContext = storeContext;
            _currentCustomer = currentCustomer;
            _customerService = customerService;
            _workContext = workContext;
            _taxService = taxService;
            _currencyService = currencyService;
        }

        #endregion
        [HttpPost("VerifyPayment")]
        [MapToApiVersion("1.0")]
        public async Task<IActionResult> VerifyPayment(VerifyPaymentDTO verifyPaymentDTO)
        {
            long transactionId = await _iPGService.VerifyPayment(verifyPaymentDTO.OrderId, verifyPaymentDTO.Authority);
            var order = await _orderService.GetOrderByIdAsync(verifyPaymentDTO.OrderId);
            var store = await _storeContext.GetCurrentStoreAsync();
            var customer = await _customerService.GetCustomerByGuidAsync(new Guid(_currentCustomer.Guid));
            var cart = await _shoppingCartService.GetShoppingCartAsync(customer, ShoppingCartType.ShoppingCart, store.Id);

            foreach (var sci in cart)
            {
                var cartItemModel = await PrepareShoppingCartItemModelAsync(cart, sci);
                await _shoppingCartService.DeleteShoppingCartItemAsync(cartItemModel.Id);
            }
            if (order.SentNotification != true)
            {

                await _smsService.SendOrderNotificationToAdmin(verifyPaymentDTO.OrderId);
                await _smsService.SendOrderNotificationToCustomer(verifyPaymentDTO.OrderId);
                order.SentNotification = true;
                await _orderService.UpdateOrderAsync(order);
            }

            return Ok(new ResponseBase<long>
            {
                Data = transactionId,
                Code = System.Net.HttpStatusCode.OK,
                Succeeded = true,
                Message = ""
            });
        }
        [HttpPost("RejectPayment/{orderId}")]
        [MapToApiVersion("1.0")]
        public async Task<IActionResult> RejectPayment(int orderId)
        {
            var order = await _orderService.GetOrderByIdAsync(orderId);
            var orderItems = await _orderService.GetOrderItemsAsync(orderId);
            foreach (var item in orderItems)
            {
                await _productService.IncreaseQuantity(item.ProductId, item.Quantity);
            }
            order.OrderStatusId = (int)OrderStatus.Rejected;

            return Ok(new ResponseBase<long>
            {
                Code = System.Net.HttpStatusCode.OK,
                Succeeded = true,
                Message = ""
            });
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

}
