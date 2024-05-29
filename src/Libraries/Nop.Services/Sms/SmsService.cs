using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using IPE.SmsIrClient;
using IPE.SmsIrClient.Models.Requests;
using Nop.Core.Configuration;
using Nop.Core.Domain.Customers;
using Nop.Core.Infrastructure;
using Nop.Data;
using Nop.Services.Customers;

namespace Nop.Services.Sms
{
    public class SmsService : ISmsService
    {

        #region Fileds
        private readonly SmsIr _smsIr;
        private readonly ICustomerService _customerService;
        private readonly ICurrentCustomer _currentCustomer;
        private readonly IRepository<CustomerPassword> _customerPasswordRepository;
        public SmsService(ICustomerService customerService, ICurrentCustomer currentCustomer, IRepository<CustomerPassword> customerPasswordRepository)
        {
            var appSettings = Singleton<AppSettings>.Instance;
            _smsIr = new SmsIr(appSettings.Get<SMS>().APIKEY);
            _customerService = customerService;
            _currentCustomer = currentCustomer;
            _customerPasswordRepository = customerPasswordRepository;
        }
        #endregion
        #region Methods
        public async Task<string> SendVerifySendAsync(string mobileNumber)
        {
            var appSettings = Singleton<AppSettings>.Instance;
            int template = appSettings.Get<SMS>().VerifyCodeTemplate;
            var random = new Random();
            int code = random.Next(1000, 9999);
            await _smsIr.VerifySendAsync(mobileNumber, template, new VerifySendParameter[] { new("Code", code.ToString()) });
            return code.ToString();
        }
        public async Task SendOrderNotificationToAdmin(int orderId)
        {

            var appSettings = Singleton<AppSettings>.Instance;
            int template = appSettings.Get<SMS>().OrderNotificationAdmin;
            var customers = await _customerService.GetAdmins();

            foreach (var customer in customers)
            {
                await _smsIr.VerifySendAsync(customer.Username, template, new VerifySendParameter[] { new("Name", customer.FirstName + " " + customer.LastName), new("ID", orderId.ToString()) });
            }


        }
        public async Task SendOrderNotificationToCustomer(int orderId)
        {
            var appSettings = Singleton<AppSettings>.Instance;
            int template = appSettings.Get<SMS>().OrderNotificationCustomer;
            var customer = await _customerService.GetCustomerByGuidAsync(new Guid(_currentCustomer.Guid));
            await _smsIr.VerifySendAsync(customer.Username, template, new VerifySendParameter[] { new("Name", !string.IsNullOrEmpty(customer.FirstName) ? customer.FirstName + " " + customer.LastName : customer.Username), new("ORDERID", orderId.ToString()) });
        }

        public async Task SendFindVehicleNotificationToAdmin(int orderId, string driverMobile, string driverName, string plate, string vehicle)
        {
            var appSettings = Singleton<AppSettings>.Instance;
            int template = appSettings.Get<SMS>().FindVehicle;
            var admins = await _customerService.GetAdmins();

            foreach (var admin in admins)
            {
                await _smsIr.VerifySendAsync(admin.Username, template, new VerifySendParameter[] { new("ORDERID", orderId.ToString()), new("DRIVERNAME", driverName), new("DRIVERMOBILE", driverMobile), new("PLATE", plate), new("VEHICLE", vehicle) });
            }
        }
        public async Task SendBoardedOrderNotificationToCustomer(int customerId)
        {
            var appSettings = Singleton<AppSettings>.Instance;
            int template = appSettings.Get<SMS>().Boarded;
            var customer = await _customerService.GetCustomerByIdAsync(customerId);
            await _smsIr.VerifySendAsync(customer.Username, template, new VerifySendParameter[] { new("CUSTOMER", !string.IsNullOrEmpty(customer.FirstName) ? customer.FirstName + " " + customer.LastName : customer.Username) });
        }
        public async Task SendCompelteOrderNotificationToCustomer(int customerId)
        {
            var appSettings = Singleton<AppSettings>.Instance;
            int template = appSettings.Get<SMS>().CompleteOrderCustomer;
            var customer = await _customerService.GetCustomerByIdAsync(customerId);
            await _smsIr.VerifySendAsync(customer.Username, template, new VerifySendParameter[] { new("CUSTOMER", !string.IsNullOrEmpty(customer.FirstName) ? customer.FirstName + " " + customer.LastName : customer.Username) });
        }
        public async Task SendComepelteNotificationToAdmin(int orderId)
        {
            var appSettings = Singleton<AppSettings>.Instance;
            int template = appSettings.Get<SMS>().CompleteOrderAdmin;
            var admins = await _customerService.GetAdmins();

            foreach (var admin in admins)
            {
                await _smsIr.VerifySendAsync(admin.Username, template, new VerifySendParameter[] { new("ORDERID", orderId.ToString()) });
            }
        }
        public async Task SendRegisterCustomerVerify(Customer customer)
        {
            var appSettings = Singleton<AppSettings>.Instance;
            int template = appSettings.Get<SMS>().VerifyResgiterCustomer;
            var password = await _customerPasswordRepository.Table.Where(p => p.CustomerId == customer.Id).FirstOrDefaultAsync();
            if (password != null && password.PasswordFormatId == (int)PasswordFormat.Clear)
                await _smsIr.VerifySendAsync(customer.Username, template, new VerifySendParameter[] { new("NAME", !string.IsNullOrEmpty(customer.FirstName) ? customer.FirstName + " " + customer.LastName : customer.Username),new("USERNAME",customer.Username), new("PASSWORD", password.Password) });

        }
        #endregion
    }
}
