using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Nop.Services.Customers;
using Nop.Services.Orders;
using Nop.Services.Shipping;
using Nop.Services.Shipping.Online;

namespace Nop.API.Controllers
{
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    [ApiController]
    [Authorize]
    public class ShippingController : ControllerBase
    {
        #region Fileds
        private readonly IOnlineShippingsService _onlineShippingsService;
        private readonly IOrderService _orderService;
        private readonly ICurrentCustomer _currentCustomer;
        private readonly ICustomerService _customerService;

        public ShippingController(IOnlineShippingsService onlineShippingsService, IOrderService orderService, ICurrentCustomer currentCustomer, ICustomerService customerService)
        {
            _onlineShippingsService = onlineShippingsService;
            _orderService = orderService;
            _currentCustomer = currentCustomer;
            _customerService = customerService;
        }
        #endregion
        #region Methods
        [HttpPost("GetShippingCost")]
        [MapToApiVersion("1.0")]
        public async Task<IActionResult> GetShippingCost(OnlineRideRequestDTO onlineRideRequest)
        {
            var data = await _onlineShippingsService.CalculatePrice(onlineRideRequest);
            return Ok(new ResponseBase<OnlineRideResponseDTO>
            {
                Data = data,
                Code = System.Net.HttpStatusCode.OK,
                Succeeded = true,
            });
        }
        [HttpGet("GetShippingDrive/{id}")]
        [MapToApiVersion("1.0")]
        public async Task<IActionResult> GetShippingDrive(int id)
        {
            var order = await _orderService.GetOrderByIdAsync(id);
            var customer = await _customerService.GetCustomerByGuidAsync(new Guid(_currentCustomer.Guid));
            if (order.CustomerId == customer.Id)
            {

                var shipping = await _onlineShippingsService.GetShippingDrive(order);


                return Ok(new ResponseBase<GetShippingDrive>
                {
                    Data = shipping,
                    Code = System.Net.HttpStatusCode.OK,
                    Succeeded = true,
                });
            }
            else
            {
                return Ok(new ResponseBase<object>
                {
                    Message = "شما به این سفارش دسترسی ندارید",
                    Data = null,
                    Code = System.Net.HttpStatusCode.Forbidden,
                    Succeeded = false,
                });
            }
        }
        #endregion
    }
}
