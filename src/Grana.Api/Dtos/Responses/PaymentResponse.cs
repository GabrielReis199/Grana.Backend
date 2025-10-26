namespace Grana.Api.Dtos.Responses;

public class PaymentResponse
{
    public int Id { get; set; }
    public byte CategoryId { get; set; }
    public string Description { get; set; } = string.Empty;
    public decimal Value { get; set; }
    public byte PaymentMethodId { get; set; }
    public DateTime CreatedAt { get; set; }
}
