namespace Nop.API.DTOs.Customer
{
    public class CustomerOrderDetailsDTO
    {
        public int Id { get; set; }
        public OrderAddress Address { get; set; }
        public OrderPayment Payment { get; set; }
        public OrderShipping Shipping { get; set; }
        public List<OrderProducts> Products { get; set; }


        public class OrderAddress
        {
            public decimal lat{ get; set; }
            public decimal lng{ get; set; }
            public string Title { get; set; }
            public string Addreess { get; set; }

        }
        public class OrderPayment
        {
            public string StatusName { get; set; }
            public int StatusId { get; set; }
            public string PaymentName { get; set; }

        }

        public class OrderShipping
        {
            public string ShippingName { get; set; }
            public string StatusName{ get; set; }
            public int StatusId{ get; set; }


        }
        public class OrderProducts {
            public int Id { get; set; }
            public string Name { get; set; }
            public string picture { get; set; }
        
            public decimal Price { get; set; }
            public int Quantity { get; set; }
            public decimal Total { get; set; }
        }
    }
}
