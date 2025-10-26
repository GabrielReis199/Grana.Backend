using Grana.Api.Dtos.Requests;
using Grana.Api.Mappings;
using Grana.Domain.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Grana.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PaymentsController : ControllerBase
{
    private readonly IPaymentRepository _paymentRepository;

    public PaymentsController(IPaymentRepository paymentRepository)
    {
        _paymentRepository = paymentRepository;
    }

    [HttpPost]
    public async Task<IActionResult> CreatePayment([FromBody] PaymentCreateRequest payment)
    {
        var newPayment = payment.ToEntity();

        await _paymentRepository.AddAsync(newPayment);

        return Created(nameof(CreatePayment), newPayment.ToResponse());
    }

    [HttpGet]
    public async Task<IActionResult> GetAllPayments()
    {
        var payments = await _paymentRepository.GetAllAsync();
        var result = payments.Select(p => p.ToResponse());

        return Ok(result);
    }
}
