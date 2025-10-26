namespace Grana.Domain.Entities;

public class Payment 
{
    public int Id { get; private set; }
    public byte CategoryId { get; private set; }
    public string Description { get; private set; } = string.Empty;
    public decimal Value { get; private set; }
    public byte PaymentMethodId { get; private set; }
    public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;

    public Payment(byte categoryId, string description, decimal value, byte paymentMethodId)
    {
        CategoryId = categoryId;
        Description = description;
        Value = value;
        PaymentMethodId = paymentMethodId;
    }

    public Payment(int id, byte categoryId, string description, decimal value, byte paymentMethodId, DateTime createdAt)
    {
        Id = id;
        CategoryId = categoryId;
        Description = description;
        Value = value;
        PaymentMethodId = paymentMethodId;
        CreatedAt = createdAt;
    }
}
