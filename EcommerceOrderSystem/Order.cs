using System.Collections.Generic;

namespace EcommerceOrderSystem
{
    internal class Order
    {
        public int OrderId { get; set; }
        public Customer Customer { get; set; }
        public string ProductName { get; set; }
        public string Category { get; set; }

        public Stack<string> StatusHistory { get; set; }

        public Order(int orderId, Customer customer, string productName, string category)
        {
            OrderId = orderId;
            Customer = customer;
            ProductName = productName;
            Category = category;

            StatusHistory = new Stack<string>();
            StatusHistory.Push("Created"); // first status
        }
    }
}