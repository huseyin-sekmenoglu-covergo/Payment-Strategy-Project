public interface IPaymentStrategy
{
    string ProcessPayment(Order order);
}