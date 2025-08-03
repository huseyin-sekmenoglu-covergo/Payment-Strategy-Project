using System;

public class CreditCardPaymentStrategy : IPaymentStrategy
{
    public string ProcessPayment(Order order)
    {
        string transactionId = Guid.NewGuid().ToString();
        Console.WriteLine($"Processing credit card payment for Order {order.Id}");
        return transactionId;
    }
}