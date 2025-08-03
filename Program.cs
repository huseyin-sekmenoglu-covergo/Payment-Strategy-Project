using System;
using Microsoft.Extensions.DependencyInjection;

class Program
{
    static void Main()
    {
        var services = new ServiceCollection();
        services.AddSingleton<IPaymentStrategy, CreditCardPaymentStrategy>();
        services.AddSingleton<IPaymentStrategy, PayPalPaymentStrategy>();
        services.AddSingleton<PaymentStrategyResolver>();
        services.AddTransient<OrderProcessor>();

        var provider = services.BuildServiceProvider();

        var order = new Order
        {
            Id = 1,
            ProductName = "Laptop",
            Amount = 1200m,
            PaymentMethod = PaymentMethod.CreditCard
        };

        var processor = provider.GetRequiredService<OrderProcessor>();
        processor.Process(order);

        Console.WriteLine($"Final Transaction ID: {order.PaymentTransactionId}");
    }
}