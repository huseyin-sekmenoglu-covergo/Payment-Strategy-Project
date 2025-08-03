public class Order
{
    public int Id { get; set; }
    public string? ProductName { get; set; }
    public decimal Amount { get; set; }
    public string? CustomerEmail { get; set; }
    public PaymentMethod PaymentMethod { get; set; }
    public string? Status { get; set; }
    public string? PaymentTransactionId { get; set; }
}