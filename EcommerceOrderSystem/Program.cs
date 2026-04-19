using EcommerceOrderSystem;
using System;
using System.Collections.Generic;

Customer c1 = new Customer(1, "Dibyajyoti");
Customer c2 = new Customer(2, "Rahul");

// Dictionary → store customers using ID
Dictionary<int, Customer> customers = new Dictionary<int, Customer>();
customers.Add(c1.Id, c1);
customers.Add(c2.Id, c2);

// List → store all orders
List<Order> orders = new List<Order>();

Order o1 = new Order(101, c1, "Laptop", "Electronics");
Order o2 = new Order(102, c2, "Shoes", "Fashion");

orders.Add(o1);
orders.Add(o2);

// HashSet → store unique categories
HashSet<string> categories = new HashSet<string>();
categories.Add(o1.Category);
categories.Add(o2.Category);
categories.Add("Electronics"); // duplicate (won’t be added)

// Queue → processing orders
Queue<Order> orderQueue = new Queue<Order>();
orderQueue.Enqueue(o1);
orderQueue.Enqueue(o2);

// Print data
Console.WriteLine("All Orders:");
foreach (var order in orders)
{
    Console.WriteLine(order.ProductName);
}

Console.WriteLine("\nCategories:");
foreach (var cat in categories)
{
    Console.WriteLine(cat);
}
Console.WriteLine("\nProcessing Orders...\n");

while (orderQueue.Count > 0)
{
    Order currentOrder = orderQueue.Dequeue();

    // Update status step by step
    currentOrder.StatusHistory.Push("Processing");
    currentOrder.StatusHistory.Push("Shipped");
    currentOrder.StatusHistory.Push("Delivered");

    Console.WriteLine($"Order {currentOrder.OrderId} processed.");
}
Console.WriteLine("\nOrder Status History:\n");

foreach (var order in orders)
{
    Console.WriteLine($"Order {order.OrderId} Status:");

    foreach (var status in order.StatusHistory)
    {
        Console.WriteLine(status);
    }

    Console.WriteLine();
}
Console.WriteLine("Updating Order 101...\n");

Order orderToUpdate = orders.Find(o => o.OrderId == 101);

if (orderToUpdate != null)
{
    orderToUpdate.ProductName = "Gaming Laptop";
    orderToUpdate.StatusHistory.Push("Updated");

    Console.WriteLine("Order updated successfully.");
}
Console.WriteLine("\nRemoving Order 102...\n");

Order orderToRemove = orders.Find(o => o.OrderId == 102);

if (orderToRemove != null)
{
    orders.Remove(orderToRemove);
    Console.WriteLine("Order removed successfully.");
}
Console.WriteLine("\nFinal Orders List:\n");

foreach (var order in orders)
{
    Console.WriteLine($"OrderId: {order.OrderId}, Product: {order.ProductName}");
}