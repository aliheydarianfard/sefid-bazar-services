using System.Globalization;
using System.Net;
using DocumentFormat.OpenXml.Spreadsheet;
using Irony.Parsing;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Nop.API.DTOs.Catalog;
using Nop.API.DTOs.ShoppingCart;
using Nop.Core;
using Nop.Core.Caching;
using Nop.Core.Domain.Catalog;
using Nop.Core.Domain.Common;
using Nop.Core.Domain.Customers;
using Nop.Core.Domain.Media;
using Nop.Core.Domain.Orders;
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
using Nop.Services.Tax;
using Nop.Services.Vendors;
using Nop.Web.Models.ShoppingCart;
using static Nop.API.DTOs.ShoppingCart.ShoppingCartDTO;
using static Nop.API.DTOs.ShoppingCart.ShoppingCartDTO.DiscountBoxModel;

namespace Nop.API.Controllers
{
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    [ApiController]
    [Authorize]
    public class ShoppingCartController : ControllerBase
    {
        ///TODO:REFACTOR AND SEPRATE
        #region Fileds
        private readonly IProductService _productService;
        private readonly IWorkContext _workContext;
        private readonly IStoreContext _storeContext;
        private readonly IShoppingCartService _shoppingCartService;
        private readonly ICustomerActivityService _customerActivityService;
        private readonly ILocalizationService _localizationService;
        private readonly ICurrentCustomer _currentCustomer;
        private readonly ICustomerService _customerService;
        private readonly IGenericAttributeService _genericAttributeService;
        private readonly IOrderProcessingService _orderProcessingService;
        private readonly ICurrencyService _currencyService;
        private readonly IPriceFormatter _priceFormatter;
        private readonly ShoppingCartSettings _shoppingCartSettings;
        private readonly OrderSettings _orderSettings;
        private readonly CatalogSettings _catalogSettings;
        private readonly VendorSettings _vendorSettings;
        private readonly CommonSettings _commonSettings;
        private readonly IDiscountService _discountService;
        private readonly IPaymentPluginManager _paymentPluginManager;
        private readonly IUrlRecordService _urlRecordService;
        private readonly IProductAttributeFormatter _productAttributeFormatter;
        private readonly IVendorService _vendorService;
        private readonly ITaxService _taxService;
        private readonly MediaSettings _mediaSettings;
        private readonly IStaticCacheManager _staticCacheManager;
        private readonly IWebHelper _webHelper;
        private readonly IPictureService _pictureService;
        private readonly ICheckoutAttributeService _checkoutAttributeService;
        private readonly IPermissionService _permissionService;
        private readonly ICheckoutAttributeParser _checkoutAttributeParser;
        private readonly IDownloadService _downloadService;
        private readonly IOrderTotalCalculationService _orderTotalCalculationService;
        private readonly TaxSettings _taxSettings;
        private readonly ShippingSettings _shippingSettings;
        private readonly IGiftCardService _giftCardService;
        private readonly IPaymentService _paymentService;
        private readonly RewardPointsSettings _rewardPointsSettings;
        public ShoppingCartController(IProductService productService, IWorkContext workContext, IStoreContext storeContext, IShoppingCartService shoppingCartService, ICustomerActivityService customerActivityService, ILocalizationService localizationService, ShoppingCartSettings shoppingCartSettings, ICurrentCustomer currentCustomer, ICustomerService customerService, OrderSettings orderSettings, CatalogSettings catalogSettings, VendorSettings vendorSettings, IGenericAttributeService genericAttributeService, IOrderProcessingService orderProcessingService, ICurrencyService currencyService, IPriceFormatter priceFormatter, IDiscountService discountService, IPaymentPluginManager paymentPluginManager, IUrlRecordService urlRecordService, IProductAttributeFormatter productAttributeFormatter, IVendorService vendorService, ITaxService taxService, MediaSettings mediaSettings, IStaticCacheManager staticCacheManager, IWebHelper webHelper, IPictureService pictureService, ICheckoutAttributeService checkoutAttributeService, IPermissionService permissionService, ICheckoutAttributeParser checkoutAttributeParser, IDownloadService downloadService, CommonSettings commonSettings = null, IOrderTotalCalculationService orderTotalCalculationService = null, TaxSettings taxSettings = null, ShippingSettings shippingSettings = null, IGiftCardService giftCardService = null, IPaymentService paymentService = null, RewardPointsSettings rewardPointsSettings = null)
        {
            _productService = productService;
            _workContext = workContext;
            _storeContext = storeContext;
            _shoppingCartService = shoppingCartService;
            _customerActivityService = customerActivityService;
            _localizationService = localizationService;
            _shoppingCartSettings = shoppingCartSettings;
            _currentCustomer = currentCustomer;
            _customerService = customerService;
            _orderSettings = orderSettings;
            _catalogSettings = catalogSettings;
            _vendorSettings = vendorSettings;
            _genericAttributeService = genericAttributeService;
            _orderProcessingService = orderProcessingService;
            _currencyService = currencyService;
            _priceFormatter = priceFormatter;
            _discountService = discountService;
            _paymentPluginManager = paymentPluginManager;
            _urlRecordService = urlRecordService;
            _productAttributeFormatter = productAttributeFormatter;
            _vendorService = vendorService;
            _taxService = taxService;
            _mediaSettings = mediaSettings;
            _staticCacheManager = staticCacheManager;
            _webHelper = webHelper;
            _pictureService = pictureService;
            _checkoutAttributeService = checkoutAttributeService;
            _permissionService = permissionService;
            _checkoutAttributeParser = checkoutAttributeParser;
            _downloadService = downloadService;
            _commonSettings = commonSettings;
            _orderTotalCalculationService = orderTotalCalculationService;
            _taxSettings = taxSettings;
            _shippingSettings = shippingSettings;
            _giftCardService = giftCardService;
            _paymentService = paymentService;
            _rewardPointsSettings = rewardPointsSettings;
        }
        #endregion

        #region Methods
        [HttpGet("GetCart")]
        [MapToApiVersion("1.0")]
        public async Task<IActionResult> GetCart()
        {
            //if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.EnableShoppingCart))
            //    return RedirectToRoute("Homepage");
            var store = await _storeContext.GetCurrentStoreAsync();
            var customer = await _customerService.GetCustomerByGuidAsync(new Guid(_currentCustomer.Guid));
            var cart = await _shoppingCartService.GetShoppingCartAsync(customer, ShoppingCartType.ShoppingCart, store.Id);
            var model = new ShoppingCartDTO();
            if (cart.Count == 0)
                return BadRequest(new ResponseBase<object>
                {
                    Succeeded = false,
                    Code = HttpStatusCode.NotFound,
                    Message = "سبد خرید شما خالی است!"
                });



            //simple properties
            model.OnePageCheckoutEnabled = _orderSettings.OnePageCheckoutEnabled;
            ///TODO:CHECK IT
            if (!cart.Any())
                return BadRequest();

            model.IsEditable = true;
            model.ShowProductImages = _shoppingCartSettings.ShowProductImagesOnShoppingCart;
            model.ShowSku = _catalogSettings.ShowSkuOnProductDetailsPage;
            model.ShowVendorName = _vendorSettings.ShowVendorOnOrderDetailsPage;


            var checkoutAttributesXml = await _genericAttributeService.GetAttributeAsync<string>(customer,
                NopCustomerDefaults.CheckoutAttributes, store.Id);
            var minOrderSubtotalAmountOk = await _orderProcessingService.ValidateMinOrderSubtotalAmountAsync(cart);
            if (!minOrderSubtotalAmountOk)
            {
                var minOrderSubtotalAmount = await _currencyService.ConvertFromPrimaryStoreCurrencyAsync(_orderSettings.MinOrderSubtotalAmount, await _workContext.GetWorkingCurrencyAsync());
                model.MinOrderSubtotalWarning = string.Format(await _localizationService.GetResourceAsync("Checkout.MinOrderSubtotalAmount"), await _priceFormatter.FormatPriceAsync(minOrderSubtotalAmount, true, false));
            }

            model.TermsOfServiceOnShoppingCartPage = _orderSettings.TermsOfServiceOnShoppingCartPage;
            model.TermsOfServiceOnOrderConfirmPage = _orderSettings.TermsOfServiceOnOrderConfirmPage;
            model.TermsOfServicePopup = _commonSettings.PopupForTermsOfServiceLinks;
            model.DisplayTaxShippingInfo = _catalogSettings.DisplayTaxShippingInfoShoppingCart;

            //discount and gift card boxes
            model.DiscountBox.Display = _shoppingCartSettings.ShowDiscountBox;
            var discountCouponCodes = await _customerService.ParseAppliedDiscountCouponCodesAsync(customer);
            foreach (var couponCode in discountCouponCodes)
            {
                var discount = await (await _discountService.GetAllDiscountsAsync(couponCode: couponCode))
                    .FirstOrDefaultAwaitAsync(async d => d.RequiresCouponCode && (await _discountService.ValidateDiscountAsync(d, customer)).IsValid);

                if (discount != null)
                {
                    model.DiscountBox.AppliedDiscountsWithCodes.Add(new DiscountInfoModel
                    {
                        Id = discount.Id,
                        CouponCode = discount.CouponCode
                    });
                }
            }

            model.GiftCardBox.Display = _shoppingCartSettings.ShowGiftCardBox;

            //cart warnings
            var cartWarnings = await _shoppingCartService.GetShoppingCartWarningsAsync(cart, checkoutAttributesXml, false);
            foreach (var warning in cartWarnings)
                model.Warnings.Add(warning);

            //checkout attributes
            model.CheckoutAttributes = await PrepareCheckoutAttributeModelsAsync(cart);

            //cart items
            foreach (var sci in cart)
            {
                var cartItemModel = await PrepareShoppingCartItemModelAsync(cart, sci);
                model.Items.Add(cartItemModel);
            }

            //payment methods
            //all payment methods (do not filter by country here as it could be not specified yet)
            var paymentMethods = await (await _paymentPluginManager
                .LoadActivePluginsAsync(customer, store.Id))
                .WhereAwait(async pm => !await pm.HidePaymentMethodAsync(cart)).ToListAsync();
            //payment methods displayed during checkout (not with "Button" type)
            var nonButtonPaymentMethods = paymentMethods
                .Where(pm => pm.PaymentMethodType != PaymentMethodType.Button)
                .ToList();
            //"button" payment methods(*displayed on the shopping cart page)
            var buttonPaymentMethods = paymentMethods
                .Where(pm => pm.PaymentMethodType == PaymentMethodType.Button)
                .ToList();
            foreach (var pm in buttonPaymentMethods)
            {
                if (await _shoppingCartService.ShoppingCartIsRecurringAsync(cart) && pm.RecurringPaymentType == RecurringPaymentType.NotSupported)
                    continue;

                var viewComponent = pm.GetPublicViewComponent();
                model.ButtonPaymentMethodViewComponents.Add(viewComponent);
            }
            //hide "Checkout" button if we have only "Button" payment methods
            model.HideCheckoutButton = !nonButtonPaymentMethods.Any() && model.ButtonPaymentMethodViewComponents.Any();

            //order review data
            //if (prepareAndDisplayOrderReviewData)
            //{
            //    model.OrderReviewData = await PrepareOrderReviewDataModelAsync(cart);
            //}


            return Ok(new ResponseBase<ShoppingCartDTO>
            {
                Data = model,
                Code = HttpStatusCode.OK,
                Succeeded = true,

            });
        }

        [HttpGet("GetTotal")]
        [MapToApiVersion("1.0")]
        public virtual async Task<IActionResult> PrepareOrderTotalsModelAsync()
        {
            var model = new OrderTotalsDTO
            {
                IsEditable = true
            };

            var store = await _storeContext.GetCurrentStoreAsync();
            var customer = await _customerService.GetCustomerByGuidAsync(new Guid(_currentCustomer.Guid));
            var cart = await _shoppingCartService.GetShoppingCartAsync(customer, ShoppingCartType.ShoppingCart, store.Id);


            if (cart.Any())
            {
                //subtotal
                var subTotalIncludingTax = await _workContext.GetTaxDisplayTypeAsync() == TaxDisplayType.IncludingTax && !_taxSettings.ForceTaxExclusionFromOrderSubtotal;
                var (orderSubTotalDiscountAmountBase, _, subTotalWithoutDiscountBase, _, _) = await _orderTotalCalculationService.GetShoppingCartSubTotalAsync(cart, subTotalIncludingTax);
                var subtotalBase = subTotalWithoutDiscountBase;
                var currentCurrency = await _workContext.GetWorkingCurrencyAsync();
                var subtotal = await _currencyService.ConvertFromPrimaryStoreCurrencyAsync(subtotalBase, currentCurrency);
                var currentLanguage = await _workContext.GetWorkingLanguageAsync();
                model.SubTotal = await _priceFormatter.FormatPriceAsync(subtotal, true, currentCurrency, currentLanguage.Id, subTotalIncludingTax);
                model.SubTotalValue = subtotal.ToString("N0");
                if (orderSubTotalDiscountAmountBase > decimal.Zero)
                {
                    var orderSubTotalDiscountAmount = await _currencyService.ConvertFromPrimaryStoreCurrencyAsync(orderSubTotalDiscountAmountBase, currentCurrency);
                    model.SubTotalDiscount = await _priceFormatter.FormatPriceAsync(-orderSubTotalDiscountAmount, true, currentCurrency, currentLanguage.Id, subTotalIncludingTax);
                }

                //shipping info
                model.RequiresShipping = await _shoppingCartService.ShoppingCartRequiresShippingAsync(cart);


                if (model.RequiresShipping)
                {
                    var shoppingCartShippingBase = await _orderTotalCalculationService.GetShoppingCartShippingTotalAsync(cart);
                    if (shoppingCartShippingBase.HasValue)
                    {
                        var shoppingCartShipping = await _currencyService.ConvertFromPrimaryStoreCurrencyAsync(shoppingCartShippingBase.Value, currentCurrency);
                        model.Shipping = await _priceFormatter.FormatShippingPriceAsync(shoppingCartShipping, true);

                        //selected shipping method
                        var shippingOption = await _genericAttributeService.GetAttributeAsync<ShippingOption>(customer,
                            NopCustomerDefaults.SelectedShippingOptionAttribute, store.Id);
                        if (shippingOption != null)
                            model.SelectedShippingMethod = shippingOption.Name;
                    }
                }
                else
                {
                    model.HideShippingTotal = _shippingSettings.HideShippingTotal;
                }

                //payment method fee
                var paymentMethodSystemName = await _genericAttributeService.GetAttributeAsync<string>(customer, NopCustomerDefaults.SelectedPaymentMethodAttribute, store.Id);
                var paymentMethodAdditionalFee = await _paymentService.GetAdditionalHandlingFeeAsync(cart, paymentMethodSystemName);
                var (paymentMethodAdditionalFeeWithTaxBase, _) = await _taxService.GetPaymentMethodAdditionalFeeAsync(paymentMethodAdditionalFee, customer);
                if (paymentMethodAdditionalFeeWithTaxBase > decimal.Zero)
                {
                    var paymentMethodAdditionalFeeWithTax = await _currencyService.ConvertFromPrimaryStoreCurrencyAsync(paymentMethodAdditionalFeeWithTaxBase, currentCurrency);
                    model.PaymentMethodAdditionalFee = await _priceFormatter.FormatPaymentMethodAdditionalFeeAsync(paymentMethodAdditionalFeeWithTax, true);
                }

                //tax
                bool displayTax;
                bool displayTaxRates;
                if (_taxSettings.HideTaxInOrderSummary && await _workContext.GetTaxDisplayTypeAsync() == TaxDisplayType.IncludingTax)
                {
                    displayTax = false;
                    displayTaxRates = false;
                }
                else
                {
                    var (shoppingCartTaxBase, taxRates) = await _orderTotalCalculationService.GetTaxTotalAsync(cart);
                    var shoppingCartTax = await _currencyService.ConvertFromPrimaryStoreCurrencyAsync(shoppingCartTaxBase, currentCurrency);

                    if (shoppingCartTaxBase == 0 && _taxSettings.HideZeroTax)
                    {
                        displayTax = false;
                        displayTaxRates = false;
                    }
                    else
                    {
                        displayTaxRates = _taxSettings.DisplayTaxRates && taxRates.Any();
                        displayTax = !displayTaxRates;

                        model.Tax = await _priceFormatter.FormatPriceAsync(shoppingCartTax, true, false);
                        model.TaxValue = shoppingCartTax.ToString("N0");
                        foreach (var tr in taxRates)
                        {
                            model.TaxRates.Add(new OrderTotalsDTO.TaxRate
                            {
                                Rate = _priceFormatter.FormatTaxRate(tr.Key),
                                Value = await _priceFormatter.FormatPriceAsync(await _currencyService.ConvertFromPrimaryStoreCurrencyAsync(tr.Value, currentCurrency), true, false),
                            });
                        }
                    }
                }

                model.DisplayTaxRates = displayTaxRates;
                model.DisplayTax = displayTax;

                //total
                var (shoppingCartTotalBase, orderTotalDiscountAmountBase, _, appliedGiftCards, redeemedRewardPoints, redeemedRewardPointsAmount) = await _orderTotalCalculationService.GetShoppingCartTotalAsync(cart);
                if (shoppingCartTotalBase.HasValue)
                {
                    var shoppingCartTotal = await _currencyService.ConvertFromPrimaryStoreCurrencyAsync(shoppingCartTotalBase.Value, currentCurrency);
                    model.OrderTotal = await _priceFormatter.FormatPriceAsync(shoppingCartTotal, true, false);
                }

                //discount
                if (orderTotalDiscountAmountBase > decimal.Zero)
                {
                    var orderTotalDiscountAmount = await _currencyService.ConvertFromPrimaryStoreCurrencyAsync(orderTotalDiscountAmountBase, currentCurrency);
                    model.OrderTotalDiscount = await _priceFormatter.FormatPriceAsync(-orderTotalDiscountAmount, true, false);
                }

                //gift cards
                if (appliedGiftCards != null && appliedGiftCards.Any())
                {
                    foreach (var appliedGiftCard in appliedGiftCards)
                    {
                        var gcModel = new OrderTotalsDTO.GiftCard
                        {
                            Id = appliedGiftCard.GiftCard.Id,
                            CouponCode = appliedGiftCard.GiftCard.GiftCardCouponCode,
                        };
                        var amountCanBeUsed = await _currencyService.ConvertFromPrimaryStoreCurrencyAsync(appliedGiftCard.AmountCanBeUsed, currentCurrency);
                        gcModel.Amount = await _priceFormatter.FormatPriceAsync(-amountCanBeUsed, true, false);

                        var remainingAmountBase = await _giftCardService.GetGiftCardRemainingAmountAsync(appliedGiftCard.GiftCard) - appliedGiftCard.AmountCanBeUsed;
                        var remainingAmount = await _currencyService.ConvertFromPrimaryStoreCurrencyAsync(remainingAmountBase, currentCurrency);
                        gcModel.Remaining = await _priceFormatter.FormatPriceAsync(remainingAmount, true, false);

                        model.GiftCards.Add(gcModel);
                    }
                }

                //reward points to be spent (redeemed)
                if (redeemedRewardPointsAmount > decimal.Zero)
                {
                    var redeemedRewardPointsAmountInCustomerCurrency = await _currencyService.ConvertFromPrimaryStoreCurrencyAsync(redeemedRewardPointsAmount, currentCurrency);
                    model.RedeemedRewardPoints = redeemedRewardPoints;
                    model.RedeemedRewardPointsAmount = await _priceFormatter.FormatPriceAsync(-redeemedRewardPointsAmountInCustomerCurrency, true, false);
                }

                //reward points to be earned
                if (_rewardPointsSettings.Enabled && _rewardPointsSettings.DisplayHowMuchWillBeEarned && shoppingCartTotalBase.HasValue)
                {
                    //get shipping total
                    var shippingBaseInclTax = !model.RequiresShipping ? 0 : (await _orderTotalCalculationService.GetShoppingCartShippingTotalAsync(cart, true)).shippingTotal ?? 0;

                    //get total for reward points
                    var totalForRewardPoints = _orderTotalCalculationService
                        .CalculateApplicableOrderTotalForRewardPoints(shippingBaseInclTax, shoppingCartTotalBase.Value);
                    if (totalForRewardPoints > decimal.Zero)
                        model.WillEarnRewardPoints = await _orderTotalCalculationService.CalculateRewardPointsAsync(customer, totalForRewardPoints);
                }
            }

            return Ok(new ResponseBase<OrderTotalsDTO>
            {
                Data = model,
                Succeeded = true,
                Code = HttpStatusCode.OK
            });
        }


        [HttpGet("GetBasketCount")]
        [MapToApiVersion("1.0")]
        public async Task<IActionResult> GetBasketCount()
        {
            if (!string.IsNullOrEmpty(_currentCustomer.Guid))
            {

                var customer = await _customerService.GetCustomerByGuidAsync(new Guid(_currentCustomer.Guid));
                var store = await _storeContext.GetCurrentStoreAsync();
                var shoppingCarts = await _shoppingCartService.GetShoppingCartAsync(customer, ShoppingCartType.ShoppingCart, store.Id);
                var products = await _productService.GetProductsByIdsAsync(shoppingCarts.Select(cart => cart.ProductId).ToArray());
                var shoppingCartItemsDto = shoppingCarts.Select(cart => new ShoppingCartItemDto
                {
                    Id = cart.Id,
                    AttributesXml = cart.AttributesXml,
                    CreatedOnUtc = cart.CreatedOnUtc,
                    CustomerEnteredPrice = cart.CustomerEnteredPrice,
                    CustomerId = cart.CustomerId,
                    ProductId = cart.ProductId,
                    Quantity = cart.Quantity,
                    RentalEndDateUtc = cart.RentalEndDateUtc,
                    RentalStartDateUtc = cart.RentalStartDateUtc,
                    ShoppingCartType = cart.ShoppingCartType,
                    ShoppingCartTypeId = cart.ShoppingCartTypeId,
                    StoreId = cart.StoreId,
                    UpdatedOnUtc = cart.UpdatedOnUtc
                }).ToList();

                // Update unit prices in DTOs based on products
                foreach (var product in products)
                {
                    var selectedItem = shoppingCartItemsDto.FirstOrDefault(cart => cart.ProductId == product.Id);

                    if (selectedItem != null)
                    {
                        selectedItem.UnitPrice = product.Price;
                    }
                }




                return Ok(new ResponseBase<IList<ShoppingCartItemDto>>
                {
                    Succeeded = true,
                    Code = HttpStatusCode.OK,
                    Data = shoppingCartItemsDto,
                });
            }
            else
            {
                return Ok(new ResponseBase<object>
                {
                    Succeeded = true,
                    Code = HttpStatusCode.OK,
                    Data = null,
                });
            }
        }
        [HttpPost("AddProductToCard")]
        [MapToApiVersion("1.0")]
        public async Task<IActionResult> AddProductToCard(AddProductToCardDTO model)
        {
            if (!string.IsNullOrEmpty(_currentCustomer.Guid))
            {


                var cartType = ShoppingCartType.ShoppingCart;
                var product = await _productService.GetProductByIdAsync(model.ProductId);

                if (product == null)
                {

                    //no product found
                    return BadRequest(new ResponseBase<Object>
                    {
                        Code = HttpStatusCode.NotFound,
                        Data = null,
                        Message = "No product found with the specified ID",
                        Succeeded = false
                    });
                }



                //// check condation
                ///  //we can add only simple products
                //if (product.ProductType != ProductType.SimpleProduct)
                //    return Json(new { redirect = redirectUrl });

                ////products with "minimum order quantity" more than a specified qty
                //if (product.OrderMinimumQuantity > quantity)
                //{
                //    //we cannot add to the cart such products from category pages
                //    //it can confuse customers. That's why we redirect customers to the product details page
                //    return Json(new { redirect = redirectUrl });
                //}

                //if (product.CustomerEntersPrice)
                //{
                //    //cannot be added to the cart (requires a customer to enter price)
                //    return Json(new { redirect = redirectUrl });
                //}

                //if (product.IsRental)
                //{
                //    //rental products require start/end dates to be entered
                //    return Json(new { redirect = redirectUrl });
                //}

                //var allowedQuantities = _productService.ParseAllowedQuantities(product);
                //if (allowedQuantities.Length > 0)
                //{
                //    //cannot be added to the cart (requires a customer to select a quantity from dropdownlist)
                //    return Json(new { redirect = redirectUrl });
                //}

                ////allow a product to be added to the cart when all attributes are with "read-only checkboxes" type
                //var productAttributes = await _productAttributeService.GetProductAttributeMappingsByProductIdAsync(product.Id);
                //if (productAttributes.Any(pam => pam.AttributeControlType != AttributeControlType.ReadonlyCheckboxes))
                //{
                //    //product has some attributes. let a customer see them
                //    return Json(new { redirect = redirectUrl });
                //}



                //get standard warnings without attribute validations
                //first, try to find existing shopping cart item
                var customer = await _customerService.GetCustomerByGuidAsync(new Guid(_currentCustomer.Guid));
                var store = await _storeContext.GetCurrentStoreAsync();
                var cart = await _shoppingCartService.GetShoppingCartAsync(customer, cartType, store.Id);
                var shoppingCartItem = await _shoppingCartService.FindShoppingCartItemInTheCartAsync(cart, cartType, product);




                var addToCartWarnings = await _shoppingCartService
                    .GetShoppingCartItemWarningsAsync(customer, cartType,
                    product, store.Id, string.Empty,
                    decimal.Zero, null, null, model.Quantity, false, shoppingCartItem?.Id ?? 0, true, false, false, false);
                if (addToCartWarnings.Any())
                {
                    //cannot be added to the cart
                    //let's display standard warnings

                    return BadRequest(new ResponseBase<Object>
                    {
                        Code = HttpStatusCode.BadRequest,
                        Data = null,
                        Message = addToCartWarnings.FirstOrDefault().ToString(),
                        Succeeded = false
                    });

                }

                //now let's try adding product to the cart (now including product attribute validation, etc)


                addToCartWarnings = await _shoppingCartService.AddToCartAsync(customer: customer,
                    product: product,
                    shoppingCartType: cartType,
                    storeId: store.Id,

                    quantity: model.Quantity);


                if (addToCartWarnings.Any())
                {
                    return BadRequest(new ResponseBase<Object>
                    {
                        Code = HttpStatusCode.BadRequest,
                        Data = null,
                        Message = addToCartWarnings.FirstOrDefault().ToString(),
                        Succeeded = false
                    });
                }


                //activity log
                await _customerActivityService.InsertActivityAsync("PublicStore.AddToShoppingCart",
                    string.Format(await _localizationService.GetResourceAsync("ActivityLog.PublicStore.AddToShoppingCart"), product.Name), product);


                //display notification message and update appropriate blocks
                var shoppingCarts = await _shoppingCartService.GetShoppingCartAsync(customer, ShoppingCartType.ShoppingCart, store.Id);
                var products = await _productService.GetProductsByIdsAsync(shoppingCarts.Select(p => p.ProductId).ToArray());


                var shoppingCartsDto = shoppingCarts.Select(p => new ShoppingCartItemDto()
                {
                    Id = p.Id,
                    AttributesXml = p.AttributesXml,
                    CreatedOnUtc = p.CreatedOnUtc,
                    CustomerEnteredPrice = p.CustomerEnteredPrice,
                    CustomerId = p.CustomerId,
                    ProductId = p.ProductId,
                    Quantity = p.Quantity,
                    RentalEndDateUtc = p.RentalEndDateUtc,
                    RentalStartDateUtc = p.RentalStartDateUtc,
                    ShoppingCartType = p.ShoppingCartType,
                    ShoppingCartTypeId = p.ShoppingCartTypeId,
                    StoreId = p.StoreId,
                    UpdatedOnUtc = p.UpdatedOnUtc

                }).ToList();


                foreach (var pr in products)
                {
                    var selectedItem = shoppingCartsDto.FirstOrDefault(p => p.ProductId == pr.Id);

                    if (selectedItem != null)
                        selectedItem.UnitPrice = pr.Price;
                }



                //var updateflyoutcartsectionhtml = _shoppingCartSettings.MiniShoppingCartEnabled
                //    ? await RenderViewComponentToStringAsync(typeof(FlyoutShoppingCartViewComponent))
                //    : string.Empty;

                return Ok(new ResponseBase<List<ShoppingCartItemDto>>
                {
                    Succeeded = true,
                    Code = HttpStatusCode.OK,
                    Data = shoppingCartsDto
                });
            }
            else
            {
                return BadRequest(new ResponseBase<Object>
                {
                    Succeeded = false,
                    Code = HttpStatusCode.Unauthorized,
                    Data = null,
                });

            }


        }
        [HttpDelete("RemoveItem/{id}")]
        [MapToApiVersion("1.0")]
        public async Task<IActionResult> RemoveProductFromCart(int id)
        {

            //if (item) == null)
            //{
            //    return BadRequest(new ResponseBase<object>
            //    {
            //        Code = HttpStatusCode.NotFound,
            //        Data = null,
            //        Succeeded = false,
            //        Message = "محصولی در سبد خرید شما یافت نشد"
            //    });        
            //}

            await _shoppingCartService.DeleteShoppingCartItemAsync(id);


            return Ok(new ResponseBase<object>
            {
                Code = HttpStatusCode.OK,
                Succeeded = true,
            });


        }
        #endregion

        #region Utilities
        private async Task<IList<CheckoutAttributeModel>> PrepareCheckoutAttributeModelsAsync(
         IList<ShoppingCartItem> cart)
        {
            if (cart == null)
                throw new ArgumentNullException(nameof(cart));

            var model = new List<CheckoutAttributeModel>();
            var store = await _storeContext.GetCurrentStoreAsync();
            var excludeShippableAttributes = !await _shoppingCartService.ShoppingCartRequiresShippingAsync(cart);
            var checkoutAttributes =
                await _checkoutAttributeService.GetAllCheckoutAttributesAsync(store.Id,
                    excludeShippableAttributes);
            foreach (var attribute in checkoutAttributes)
            {
                var attributeModel = new CheckoutAttributeModel
                {
                    Id = attribute.Id,
                    Name = await _localizationService.GetLocalizedAsync(attribute, x => x.Name),
                    TextPrompt = await _localizationService.GetLocalizedAsync(attribute, x => x.TextPrompt),
                    IsRequired = attribute.IsRequired,
                    AttributeControlType = attribute.AttributeControlType,
                    DefaultValue = await _localizationService.GetLocalizedAsync(attribute, x => x.DefaultValue)
                };
                if (!string.IsNullOrEmpty(attribute.ValidationFileAllowedExtensions))
                {
                    attributeModel.AllowedFileExtensions = attribute.ValidationFileAllowedExtensions
                        .Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                        .ToList();
                }

                if (attribute.ShouldHaveValues())
                {
                    //values
                    var attributeValues = await _checkoutAttributeService.GetCheckoutAttributeValuesAsync(attribute.Id);
                    foreach (var attributeValue in attributeValues)
                    {
                        var attributeValueModel = new CheckoutAttributeValueModel
                        {
                            Id = attributeValue.Id,
                            Name = await _localizationService.GetLocalizedAsync(attributeValue, x => x.Name),
                            ColorSquaresRgb = attributeValue.ColorSquaresRgb,
                            IsPreSelected = attributeValue.IsPreSelected,
                        };
                        attributeModel.Values.Add(attributeValueModel);

                        //display price if allowed
                        if (await _permissionService.AuthorizeAsync(StandardPermissionProvider.DisplayPrices))
                        {
                            var (priceAdjustmentBase, _) = await _taxService.GetCheckoutAttributePriceAsync(attribute, attributeValue);
                            var priceAdjustment =
                                await _currencyService.ConvertFromPrimaryStoreCurrencyAsync(priceAdjustmentBase,
                                    await _workContext.GetWorkingCurrencyAsync());
                            if (priceAdjustmentBase > decimal.Zero)
                                attributeValueModel.PriceAdjustment =
                                    "+" + await _priceFormatter.FormatPriceAsync(priceAdjustment);
                            else if (priceAdjustmentBase < decimal.Zero)
                                attributeValueModel.PriceAdjustment =
                                    "-" + await _priceFormatter.FormatPriceAsync(-priceAdjustment);
                        }
                    }
                }

                //set already selected attributes
                var selectedCheckoutAttributes = await _genericAttributeService.GetAttributeAsync<string>(
                    await _workContext.GetCurrentCustomerAsync(),
                    NopCustomerDefaults.CheckoutAttributes, store.Id);
                switch (attribute.AttributeControlType)
                {
                    case AttributeControlType.DropdownList:
                    case AttributeControlType.RadioList:
                    case AttributeControlType.Checkboxes:
                    case AttributeControlType.ColorSquares:
                    case AttributeControlType.ImageSquares:
                        {
                            if (!string.IsNullOrEmpty(selectedCheckoutAttributes))
                            {
                                //clear default selection
                                foreach (var item in attributeModel.Values)
                                    item.IsPreSelected = false;

                                //select new values
                                var selectedValues =
                                    _checkoutAttributeParser.ParseCheckoutAttributeValues(selectedCheckoutAttributes);
                                foreach (var attributeValue in await selectedValues.SelectMany(x => x.values).ToListAsync())
                                    foreach (var item in attributeModel.Values)
                                        if (attributeValue.Id == item.Id)
                                            item.IsPreSelected = true;
                            }
                        }

                        break;
                    case AttributeControlType.ReadonlyCheckboxes:
                        {
                            //do nothing
                            //values are already pre-set
                        }

                        break;
                    case AttributeControlType.TextBox:
                    case AttributeControlType.MultilineTextbox:
                        {
                            if (!string.IsNullOrEmpty(selectedCheckoutAttributes))
                            {
                                var enteredText =
                                    _checkoutAttributeParser.ParseValues(selectedCheckoutAttributes, attribute.Id);
                                if (enteredText.Any())
                                    attributeModel.DefaultValue = enteredText[0];
                            }
                        }

                        break;
                    case AttributeControlType.Datepicker:
                        {
                            //keep in mind my that the code below works only in the current culture
                            var selectedDateStr =
                                _checkoutAttributeParser.ParseValues(selectedCheckoutAttributes, attribute.Id);
                            if (selectedDateStr.Any())
                            {
                                if (DateTime.TryParseExact(selectedDateStr[0], "D", CultureInfo.CurrentCulture,
                                    DateTimeStyles.None, out var selectedDate))
                                {
                                    //successfully parsed
                                    attributeModel.SelectedDay = selectedDate.Day;
                                    attributeModel.SelectedMonth = selectedDate.Month;
                                    attributeModel.SelectedYear = selectedDate.Year;
                                }
                            }
                        }

                        break;
                    case AttributeControlType.FileUpload:
                        {
                            if (!string.IsNullOrEmpty(selectedCheckoutAttributes))
                            {
                                var downloadGuidStr = _checkoutAttributeParser
                                    .ParseValues(selectedCheckoutAttributes, attribute.Id).FirstOrDefault();
                                _ = Guid.TryParse(downloadGuidStr, out var downloadGuid);
                                var download = await _downloadService.GetDownloadByGuidAsync(downloadGuid);
                                if (download != null)
                                    attributeModel.DefaultValue = download.DownloadGuid.ToString();
                            }
                        }

                        break;
                    default:
                        break;
                }

                model.Add(attributeModel);
            }

            return model;
        }
        private async Task<ShoppingCartItemModel> PrepareShoppingCartItemModelAsync(IList<ShoppingCartItem> cart, ShoppingCartItem sci)
        {
            if (cart == null)
                throw new ArgumentNullException(nameof(cart));

            if (sci == null)
                throw new ArgumentNullException(nameof(sci));

            var product = await _productService.GetProductByIdAsync(sci.ProductId);

            var cartItemModel = new ShoppingCartItemModel
            {
                Id = sci.Id,
                Sku = await _productService.FormatSkuAsync(product, sci.AttributesXml),
                VendorName = _vendorSettings.ShowVendorOnOrderDetailsPage ? (await _vendorService.GetVendorByProductIdAsync(product.Id))?.Name : string.Empty,
                ProductId = sci.ProductId,
                ProductName = await _localizationService.GetLocalizedAsync(product, x => x.Name),
                ProductSeName = await _urlRecordService.GetSeNameAsync(product),
                Quantity = sci.Quantity,
                UnitOldPriceValue = product.OldPrice,
                AttributeInfo = await _productAttributeFormatter.FormatAttributesAsync(product, sci.AttributesXml),
            };

            //allow editing?
            //1. setting enabled?
            //2. simple product?
            //3. has attribute or gift card?
            //4. visible individually?
            cartItemModel.AllowItemEditing = _shoppingCartSettings.AllowCartItemEditing &&
                                             product.ProductType == ProductType.SimpleProduct &&
                                             (!string.IsNullOrEmpty(cartItemModel.AttributeInfo) ||
                                              product.IsGiftCard) &&
                                             product.VisibleIndividually;

            //disable removal?
            //1. do other items require this one?
            cartItemModel.DisableRemoval = (await _shoppingCartService.GetProductsRequiringProductAsync(cart, product)).Any();

            //allowed quantities
            var allowedQuantities = _productService.ParseAllowedQuantities(product);
            foreach (var qty in allowedQuantities)
            {
                cartItemModel.AllowedQuantities.Add(new SelectListItem
                {
                    Text = qty.ToString(),
                    Value = qty.ToString(),
                    Selected = sci.Quantity == qty
                });
            }

            //recurring info
            if (product.IsRecurring)
                cartItemModel.RecurringInfo = string.Format(await _localizationService.GetResourceAsync("ShoppingCart.RecurringPeriod"),
                        product.RecurringCycleLength, await _localizationService.GetLocalizedEnumAsync(product.RecurringCyclePeriod));

            //rental info
            if (product.IsRental)
            {
                var rentalStartDate = sci.RentalStartDateUtc.HasValue
                    ? _productService.FormatRentalDate(product, sci.RentalStartDateUtc.Value)
                    : string.Empty;
                var rentalEndDate = sci.RentalEndDateUtc.HasValue
                    ? _productService.FormatRentalDate(product, sci.RentalEndDateUtc.Value)
                    : string.Empty;
                cartItemModel.RentalInfo =
                    string.Format(await _localizationService.GetResourceAsync("ShoppingCart.Rental.FormattedDate"),
                        rentalStartDate, rentalEndDate);
            }

            //unit prices
            var currentCurrency = await _workContext.GetWorkingCurrencyAsync();
            if (product.CallForPrice &&
                //also check whether the current user is impersonated
                (!_orderSettings.AllowAdminsToBuyCallForPriceProducts || _workContext.OriginalCustomerIfImpersonated == null))
            {
                cartItemModel.UnitPrice = await _localizationService.GetResourceAsync("Products.CallForPrice");
                cartItemModel.UnitPriceValue = 0;
            }
            else
            {
                var (shoppingCartUnitPriceWithDiscountBase, _) = await _taxService.GetProductPriceAsync(product, (await _shoppingCartService.GetUnitPriceAsync(sci, true)).unitPrice);
                var shoppingCartUnitPriceWithDiscount = await _currencyService.ConvertFromPrimaryStoreCurrencyAsync(shoppingCartUnitPriceWithDiscountBase, currentCurrency);
                cartItemModel.UnitPrice = await _priceFormatter.FormatPriceAsync(shoppingCartUnitPriceWithDiscount);
                cartItemModel.UnitPriceValue = shoppingCartUnitPriceWithDiscount;
            }
            //subtotal, discount
            if (product.CallForPrice &&
                //also check whether the current user is impersonated
                (!_orderSettings.AllowAdminsToBuyCallForPriceProducts || _workContext.OriginalCustomerIfImpersonated == null))
            {
                cartItemModel.SubTotal = await _localizationService.GetResourceAsync("Products.CallForPrice");
                cartItemModel.SubTotalValue = 0;
            }
            else
            {
                //sub total
                var (subTotal, shoppingCartItemDiscountBase, _, maximumDiscountQty) = await _shoppingCartService.GetSubTotalAsync(sci, true);
                var (shoppingCartItemSubTotalWithDiscountBase, _) = await _taxService.GetProductPriceAsync(product, subTotal);
                var shoppingCartItemSubTotalWithDiscount = await _currencyService.ConvertFromPrimaryStoreCurrencyAsync(shoppingCartItemSubTotalWithDiscountBase, currentCurrency);
                cartItemModel.SubTotal = await _priceFormatter.FormatPriceAsync(shoppingCartItemSubTotalWithDiscount);
                //cartItemModel.SubTotal = shoppingCartItemSubTotalWithDiscount.ToString("N0");
                cartItemModel.SubTotalValue = shoppingCartItemSubTotalWithDiscount;
                cartItemModel.MaximumDiscountedQty = maximumDiscountQty;

                //display an applied discount amount
                if (shoppingCartItemDiscountBase > decimal.Zero)
                {
                    (shoppingCartItemDiscountBase, _) = await _taxService.GetProductPriceAsync(product, shoppingCartItemDiscountBase);
                    if (shoppingCartItemDiscountBase > decimal.Zero)
                    {
                        var shoppingCartItemDiscount = await _currencyService.ConvertFromPrimaryStoreCurrencyAsync(shoppingCartItemDiscountBase, currentCurrency);
                        cartItemModel.Discount = await _priceFormatter.FormatPriceAsync(shoppingCartItemDiscount);
                        cartItemModel.DiscountValue = shoppingCartItemDiscount;
                    }
                }
            }

            //picture
            if (_shoppingCartSettings.ShowProductImagesOnShoppingCart)
            {
                cartItemModel.Picture = await PrepareCartItemPictureModelAsync(sci,
                    _mediaSettings.CartThumbPictureSize, true, cartItemModel.ProductName);
            }

            //item warnings
            var itemWarnings = await _shoppingCartService.GetShoppingCartItemWarningsAsync(
                await _workContext.GetCurrentCustomerAsync(),
                sci.ShoppingCartType,
                product,
                sci.StoreId,
                sci.AttributesXml,
                sci.CustomerEnteredPrice,
                sci.RentalStartDateUtc,
                sci.RentalEndDateUtc,
                sci.Quantity,
                false,
                sci.Id);
            foreach (var warning in itemWarnings)
                cartItemModel.Warnings.Add(warning);

            return cartItemModel;
        }
        private async Task<PictureModel> PrepareCartItemPictureModelAsync(ShoppingCartItem sci, int pictureSize, bool showDefaultPicture, string productName)
        {
            var pictureCacheKey = _staticCacheManager.PrepareKeyForShortTermCache(new("Nop.pres.cart.picture-{0}-{1}-{2}-{3}-{4}-{5}", "Nop.pres.cart.picture")
                , sci, pictureSize, true, await _workContext.GetWorkingLanguageAsync(), _webHelper.IsCurrentConnectionSecured(), await _storeContext.GetCurrentStoreAsync());

            var model = await _staticCacheManager.GetAsync(pictureCacheKey, async () =>
            {
                var product = await _productService.GetProductByIdAsync(sci.ProductId);

                //shopping cart item picture
                var sciPicture = await _pictureService.GetProductPictureAsync(product, sci.AttributesXml);

                return new PictureModel
                {
                    ImageUrl = (await _pictureService.GetPictureUrlAsync(sciPicture, pictureSize, showDefaultPicture)).Url,
                    Title = string.Format(await _localizationService.GetResourceAsync("Media.Product.ImageLinkTitleFormat"), productName),
                    AlternateText = string.Format(await _localizationService.GetResourceAsync("Media.Product.ImageAlternateTextFormat"), productName),
                };
            });

            return model;
        }
        #endregion
    }

}
