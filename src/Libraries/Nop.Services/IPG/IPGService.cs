using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Nop.Core.Configuration;
using Nop.Core.Domain.Orders;
using Nop.Core.Domain.Payments;
using Nop.Core.Infrastructure;
using Nop.Data;
using Nop.Services.Customers;
using Nop.Services.Orders;

namespace Nop.Services.IPG
{
    public class IPGService : IIPGService
    {
        private readonly HttpClient _httpClient;
        private readonly ICurrentCustomer _currentCustomer;
        private readonly IOrderService _orderService;


        public IPGService(HttpClient httpClient, ICurrentCustomer currentCustomer, IOrderService orderService)
        {
            _httpClient = httpClient;
            _currentCustomer = currentCustomer;
            _orderService = orderService;

        }

        public async Task<string> GetPaymentUrl(Order order)
        {
            var appSettings = Singleton<AppSettings>.Instance;
            var ipgInfo = appSettings.Get<Core.Configuration.IPG>();
            var model = new GetPaymentUrlDTO()
            {
                merchant_id = ipgInfo.MerchantId,
                // convert to IRR
                amount = Convert.ToDouble(order.OrderTotal) * 10,
                callback_url = $"{ipgInfo.CallbackUrl}/{order.Id}",
                description = $"پرداخت برای شناسه فاکتور {order.Id} برای  کاربر با شناسه {order.CustomerId}",
                mobile = _currentCustomer.Username,

            };

            // Serialize the DTO to JSON
            var jsonContent = JsonConvert.SerializeObject(model);
            var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync($"{ipgInfo.BaseUrl}payment/request.json", content);
            if (response.IsSuccessStatusCode)
            {
                var responseString = await response.Content.ReadAsStringAsync();
                var paymentResponse = JsonConvert.DeserializeObject<PaymentResponse>(responseString);

                return $"{ipgInfo.GateWayUrl}{paymentResponse.Data.Authority}";
            }
            else
            {
                // handle the error
                throw new Exception("Failed to get payment URL");
            }
        }

        public async Task<long> VerifyPayment(int orderId, string authority)
        {
            var appSettings = Singleton<AppSettings>.Instance;
            var ipgInfo = appSettings.Get<Core.Configuration.IPG>();
            var order = await _orderService.GetOrderByIdAsync(orderId);

            var model = new VerifyPaymentUrlDTO()
            {
                merchant_id = ipgInfo.MerchantId,
                // convert to IRR
                amount = Convert.ToDouble(order.OrderTotal)*10,
                authority = authority
            };

            // Serialize the DTO to JSON
            var jsonContent = JsonConvert.SerializeObject(model);
            var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync($"{ipgInfo.BaseUrl}payment/verify.json", content);

            if (response.IsSuccessStatusCode)
            {
                var responseString = await response.Content.ReadAsStringAsync();
                var paymentResponse = JsonConvert.DeserializeObject<VerifyResponse>(responseString);

                var data = paymentResponse.Data;
                await ChangeOrdertPopurchase(orderId, data);

                return data.ref_id;
            }
            else
            {
                // handle the error
                throw new Exception("Failed to get payment URL");
            }



        }
        private async Task ChangeOrdertPopurchase(int orderId, VerifyData data)
        {
            var order = await _orderService.GetOrderByIdAsync(orderId);
            order.CheckoutAttributeDescription = JsonConvert.SerializeObject(data);
            order.CardNumber = data.card_pan;
            order.MaskedCreditCardNumber = data.card_hash;
            order.PaymentStatusId = (int)PaymentStatus.Paid;

            await _orderService.UpdateOrderAsync(order);

        }
    }



    public class GetPaymentUrlDTO
    {
        public string merchant_id { get; set; }
        public double amount { get; set; }
        public string description { get; set; }
        public string email { get; set; }
        public string mobile { get; set; }
        public string callback_url { get; set; }

    }

    internal class PaymentResponse
    {
        public PaymentData Data { get; set; }
        public List<string> Errors { get; set; }
    }

    internal class PaymentData
    {
        public int Code { get; set; }
        public string Message { get; set; }
        public string Authority { get; set; }
        public string FeeType { get; set; }
        public int Fee { get; set; }
    }

    internal class VerifyPaymentUrlDTO
    {
        public string merchant_id { get; set; }
        public double amount { get; set; }
        public string authority { get; set; }

    }
    internal class VerifyResponse
    {
        public VerifyData Data { get; set; }
        public List<string> Errors { get; set; }
    }
    internal class VerifyData
    {
        public List<object> wages { get; set; }
        public int code { get; set; }
        public string message { get; set; }
        public string card_pan { get; set; }
        public string card_hash { get; set; }
        public long ref_id { get; set; }
        public string fee_type { get; set; }
        public int fee { get; set; }
        public long? order_id { get; set; }
    }
}
