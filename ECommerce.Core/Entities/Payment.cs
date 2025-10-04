namespace ECommerce.Core.Entities;

public class Payment  // CAMBIAR a public
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public decimal Amount { get; set; }
    public string PaymentMethod { get; set; } = string.Empty;
    public string Status { get; set; } = "Pending";
    public string TransactionId { get; set; } = string.Empty;
    public DateTime PaymentDate { get; set; } = DateTime.UtcNow;

    // Navigation property
    public virtual Order Order { get; set; } = null!;
}