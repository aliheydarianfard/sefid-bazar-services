using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Nop.Core;
using Nop.Services.Common;
using Nop.Services.Customers;
using Nop.Services.Orders;

namespace Nop.API.Controllers
{
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    [ApiController]
    [Authorize]
    public class OrderController : ControllerBase
    {
        #region Fileds
        private readonly IPdfService _pdfService;
        private readonly IOrderService _orderService;
        private readonly IWorkContext _workContext;
        private readonly ICurrentCustomer _currentCustomer;
        public OrderController(IPdfService pdfService, IOrderService orderService, IWorkContext workContext, ICurrentCustomer currentCustomer)
        {
            _pdfService = pdfService;
            _orderService = orderService;
            _workContext = workContext;
            _currentCustomer = currentCustomer;
        }
        #endregion

        #region API
        [HttpGet("GetPdf")]
        public async Task<IActionResult> GetPdf([FromQuery] int orderId)
        {

            if (_currentCustomer.Guid == null)
            {
                return Unauthorized(new ResponseBase<object>
                {
                    Succeeded = false,
                    Code = System.Net.HttpStatusCode.Unauthorized,
                    Message = "عدم دسترسی"
                });

            }
            else
            {


                var order = await _orderService.GetOrderByIdAsync(orderId);
                byte[] bytes;
                await using (var stream = new MemoryStream())
                {
                    await _pdfService.PrintOrderToPdfAsync(stream, order, await _workContext.GetWorkingLanguageAsync());
                    bytes = stream.ToArray();
                }
                return File(bytes, MimeTypes.ApplicationPdf, $"order_{order.Id}.pdf");
            }
        }
        #endregion
    }
}
