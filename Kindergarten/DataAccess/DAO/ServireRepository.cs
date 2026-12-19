using Kindergarten.DataAccess.Entity;
using Microsoft.EntityFrameworkCore;

namespace Kindergarten.DataAccess.DAO;

public class ServiceRepository
{
    private readonly AppDbContext _context;

    public ServiceRepository(AppDbContext context)
    {
        _context = context;
    }

    public List<PaidService> GetAllServices()
    {
        return _context.PaidServices
            .Include(s => s.Teacher)
            .ToList();
    }

    public List<Child> GetChildrenByService(int serviceId)
    {
        return _context.ServiceEnrollments
            .Where(e => e.ServiceId == serviceId)
            .Include(e => e.Child)
            .Select(e => e.Child)
            .Distinct()
            .ToList();
    }

    public decimal CalculateTotalProvidedServicesCost()
    {
        return _context.ServiceEnrollments.Sum(e => e.TotalCharged);
    }

    public decimal CalculateTotalDebt()
    {
        var totalCharged = _context.ServiceEnrollments.Sum(e => e.TotalCharged);
        var totalPaid = _context.Payments.Where(p => p.IsPaid).Sum(p => p.Amount);
        return totalCharged - totalPaid;
    }

    public decimal CalculateTotalCostByService(int serviceId)
    {
        return _context.ServiceEnrollments
            .Where(e => e.ServiceId == serviceId)
            .Sum(e => e.TotalCharged);
    }

    public async Task<PaidService> CreateService(PaidService service)
    {
        await _context.PaidServices.AddAsync(service);
        await _context.SaveChangesAsync();
        return service;
    }

    public async Task<ServiceEnrollment> EnrollChild(int childId, int serviceId, int monthsCount)
    {
        var service = await _context.PaidServices.FindAsync(serviceId)
            ?? throw new Exception("Услуга не найдена");

        var enrollment = new ServiceEnrollment
        {
            ChildId = childId,
            ServiceId = serviceId,
            StartDate = DateTime.UtcNow,
            MonthsCount = monthsCount,
            TotalCharged = service.PricePerMonth * monthsCount
        };

        await _context.ServiceEnrollments.AddAsync(enrollment);
        await _context.SaveChangesAsync();
        return enrollment;
    }
}
