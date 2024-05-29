using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Nop.Core.Domain.Customers;

namespace Nop.Services.Sms
{
    public interface ISmsService
    {
        Task SendBoardedOrderNotificationToCustomer(int customerId);
        Task SendComepelteNotificationToAdmin(int orderId);
        Task SendCompelteOrderNotificationToCustomer(int customerId);
        Task SendFindVehicleNotificationToAdmin(int orderId, string driverMobile, string driverName, string plate, string vehicle);
        Task SendOrderNotificationToAdmin(int orderId);
        Task SendOrderNotificationToCustomer(int orderId);
        Task SendRegisterCustomerVerify(Customer customer);
        Task<string> SendVerifySendAsync(string number);
    }
}
