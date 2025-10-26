using Grana.Api.Dtos.Requests;
using Grana.Api.Dtos.Responses;
using Grana.Domain.Entities;

namespace Grana.Api.Mappings;

public static class PaymentMapping
{
    public static Payment ToEntity(this PaymentCreateRequest request)
    {
        return new Payment(
            request.CategoryId!.Value,
            request.Description!,
            request.Value!.Value,
            request.PaymentMethodId!.Value
        );
    }

    public static PaymentResponse ToResponse(this Payment entity)
    {
        return new PaymentResponse
        {
            Id = entity.Id,
            CategoryId = entity.CategoryId,
            Description = entity.Description,
            Value = entity.Value,
            PaymentMethodId = entity.PaymentMethodId,
            CreatedAt = entity.CreatedAt
        };
    }
}
