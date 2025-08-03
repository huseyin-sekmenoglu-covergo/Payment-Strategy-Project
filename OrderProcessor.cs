using System;

public class OrderProcessor
{
    private readonly PaymentStrategyResolver _resolver;

    public OrderProcessor(PaymentStrategyResolver resolver)
    {
        _resolver = resolver;
    }

    public void Process(Order order)
    {
        var paymentStrategy = _resolver.GetPaymentStrategy(order.PaymentMethod);
        order.PaymentTransactionId = paymentStrategy.ProcessPayment(order);
        order.Status = "Paid";

        Console.WriteLine($"Order {order.Id} completed. Status: {order.Status}, Transaction ID: {order.PaymentTransactionId}");
    }
}