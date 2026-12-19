using Kindergarten.DataAccess.Entity;
using Microsoft.EntityFrameworkCore;

namespace Kindergarten.DataAccess.DAO;

public class ChildRepository
{
    private readonly AppDbContext _context;

    public ChildRepository(AppDbContext context)
    {
        _context = context;
    }

    public Child? GetChildCard(int childId)
    {
        return _context.Children
            .Include(c => c.Enrollments)
                .ThenInclude(e => e.Service)
            .Include(c => c.Payments)
                .ThenInclude(p => p.Service)
            .FirstOrDefault(c => c.ChildId == childId);
    }

    public List<Payment> GetCompletedPaymentsByChild(int childId)
    {
        return _context.Payments
            .Include(p => p.Service)
            .Where(p => p.ChildId == childId && p.IsPaid)
            .ToList();
    }

    public List<ChildDebtDto> GetDebtsByChild(int childId)
    {
        var enrollments = _context.ServiceEnrollments
            .Include(e => e.Service)
            .Where(e => e.ChildId == childId)
            .ToList();

        var payments = _context.Payments
            .Where(p => p.ChildId == childId && p.IsPaid)
            .ToList();

        var debts = new List<ChildDebtDto>();

        foreach (var group in enrollments.GroupBy(e => e.ServiceId))
        {
            var serviceTitle = group.First().Service.Title;
            var charged = group.Sum(e => e.TotalCharged);
            var paid = payments.Where(p => p.ServiceId == group.Key).Sum(p => p.Amount);
            var debt = charged - paid;

            if (debt > 0)
            {
                debts.Add(new ChildDebtDto
                {
                    ServiceId = group.Key,
                    ServiceTitle = serviceTitle,
                    ChargedAmount = charged,
                    PaidAmount = paid,
                    DebtAmount = debt
                });
            }
        }

        return debts;
    }

    public async Task<Child> CreateChild(Child child)
    {
        await _context.Children.AddAsync(child);
        await _context.SaveChangesAsync();
        return child;
    }

    public async Task<Payment> AddPayment(int childId, int serviceId, decimal amount)
    {
        var payment = new Payment
        {
            ChildId = childId,
            ServiceId = serviceId,
            Amount = amount,
            PaymentDate = DateTime.UtcNow,
            IsPaid = true
        };
        await _context.Payments.AddAsync(payment);
        await _context.SaveChangesAsync();
        return payment;
    }
}

public class ChildDebtDto
{
    public int ServiceId { get; set; }
    public string ServiceTitle { get; set; } = string.Empty;
    public decimal ChargedAmount { get; set; }
    public decimal PaidAmount { get; set; }
    public decimal DebtAmount { get; set; }
}
