using Grana.Domain.Entities;

namespace Grana.Domain.Interfaces;

public interface IPaymentRepository
{
    Task AddAsync(Payment payment);
    Task<IEnumerable<Payment>> GetAllAsync();
}
