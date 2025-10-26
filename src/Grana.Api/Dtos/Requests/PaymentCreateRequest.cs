using System.ComponentModel.DataAnnotations;

namespace Grana.Api.Dtos.Requests;

public class PaymentCreateRequest
{
    [Required(ErrorMessage = "A categoria é obrigatória para criar o pagamento")]
    [Range(1, byte.MaxValue, ErrorMessage = "A categoria deve ser maior que zero")]
    public byte? CategoryId { get; set; }

    [Required(ErrorMessage = "A descrição é obrigatória para criar o pagamento")]
    [StringLength(100, ErrorMessage = "A descrição deve ter no máximo 100 caracteres")]
    public string? Description { get; set; }

    [Required(ErrorMessage = "O valor é obrigatório para criar o pagamento")]
    [Range(0.01, double.MaxValue, ErrorMessage = "O valor deve ser maior que zero")]
    public decimal? Value { get; set; }

    [Required(ErrorMessage = "O método de pagamento é obrigatório para criar o pagamento")]
    [Range(1, byte.MaxValue, ErrorMessage = "O método de pagamento deve ser maior que zero")]
    public byte? PaymentMethodId { get; set; }
}
    