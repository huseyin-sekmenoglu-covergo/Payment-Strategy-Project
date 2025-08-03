using System;
using System.Collections.Generic;
using System.Linq;

public class PaymentStrategyResolver
{
    private readonly Dictionary<PaymentMethod, IPaymentStrategy> _strategies;

    public PaymentStrategyResolver(IEnumerable<IPaymentStrategy> strategies)
    {
        _strategies = strategies.ToDictionary(
            strategy => strategy switch
            {
                CreditCardPaymentStrategy => PaymentMethod.CreditCard,
                PayPalPaymentStrategy => PaymentMethod.PayPal,
                _ => throw new NotSupportedException("Unsupported payment method")
            }
        );
    }

    public IPaymentStrategy GetPaymentStrategy(PaymentMethod method)
    {
        if (_strategies.TryGetValue(method, out var strategy))
        {
            return strategy;
        }

        throw new NotSupportedException($"Payment method {method} is not supported.");
    }
}