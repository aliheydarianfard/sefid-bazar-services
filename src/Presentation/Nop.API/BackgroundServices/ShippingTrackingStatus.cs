
using Nop.Core.Domain.Orders;
using Nop.Core.Domain.Shipping;
using Nop.Data;
using Nop.Services.Common;
using Nop.Services.Orders;
using Nop.Services.Shipping;
using Nop.Services.Shipping.Online;

namespace Nop.API.BackgroundServices
{
    public class ShippingTrackingStatus : BackgroundService
    {
     
       
        private readonly IServiceScopeFactory _serviceScopeFactory;
        

        public ShippingTrackingStatus(IServiceScopeFactory serviceScopeFactory)
        {

            _serviceScopeFactory = serviceScopeFactory;
   
        }
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
           
                using var scope = _serviceScopeFactory.CreateScope();
               
                var orderService = scope.ServiceProvider.GetRequiredService<IRepository<Order>>();
                var onlineShippingsService = scope.ServiceProvider.GetRequiredService<IOnlineShippingsService>();
                var addressService = scope.ServiceProvider.GetRequiredService<IAddressService>();

                while (!stoppingToken.IsCancellationRequested)
                {

                  
                    var orders = await orderService.Table.Where(p => p.OrderStatusId == (int)OrderStatus.Processing && !string.IsNullOrEmpty(p.ShippingRideId)).ToListAsync();
                 
                    foreach (var order in orders)
                    {
                        await onlineShippingsService.RefreshRide(order);
                    }
                    await Task.Delay(TimeSpan.FromSeconds(10), stoppingToken);

                }

        }
    }
}
