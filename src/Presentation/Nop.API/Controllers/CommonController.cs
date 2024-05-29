using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Nop.Core.Caching;
using Nop.Services.Customers;

namespace Nop.API.Controllers
{
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    [ApiController]
    [Authorize]
    public class CommonController : ControllerBase
    {
        #region filed
        private readonly ICurrentCustomer _currentCustomer;
        private readonly ICustomerService _customerService;
        private readonly IStaticCacheManager _staticCacheManager;


        #endregion

        #region ctor
        public CommonController(ICurrentCustomer currentCustomer, ICustomerService customerService, IStaticCacheManager staticCacheManager)
        {
            _currentCustomer = currentCustomer;
            _customerService = customerService;
            _staticCacheManager = staticCacheManager;
        }
        #endregion
        [HttpPost("ClearCache")]
        public virtual async Task<IActionResult> ClearCache()
        {
            var customer = await _customerService.GetCustomerByGuidAsync(new Guid(_currentCustomer.Guid));
            var isAdmin = await _customerService.isAdmin(customer.Id);
            if (!isAdmin)
                return Forbid();

            await _staticCacheManager.ClearAsync();
            return Ok();
        }
    }
}
