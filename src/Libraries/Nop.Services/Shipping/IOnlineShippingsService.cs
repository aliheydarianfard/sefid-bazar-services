using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Nop.Core.Domain.Orders;
using Nop.Services.Shipping.Online;

namespace Nop.Services.Shipping
{
    public interface IOnlineShippingsService
    {
        Task<OnlineRideResponseDTO> CalculatePrice(OnlineRideRequestDTO onlineRideRequest);
        Task<GetShippingDrive> GetShippingDrive(Order order);
        Task RefreshRide(Order order);
        Task TakeRide(int orderId,int customerId);
       

    }
}
