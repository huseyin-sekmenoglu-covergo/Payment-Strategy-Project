using System;

public class PayPalPaymentStrategy : IPaymentStrategy
{
    public string ProcessPayment(Order order)
    {
        string transactionId = Guid.NewGuid().ToString();
        Console.WriteLine($"Processing PayPal payment for Order {order.Id}");
        return transactionId;
    }
}