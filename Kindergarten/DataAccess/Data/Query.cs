using Kindergarten.DataAccess.DAO;
using Kindergarten.DataAccess.Entity;

namespace Kindergarten.DataAccess.Data;

public class Query
{
    public List<PaidService> GetAllServices([Service] ServiceRepository repo)
        => repo.GetAllServices();

    public List<Child> GetChildrenByService([Service] ServiceRepository repo, int serviceId)
        => repo.GetChildrenByService(serviceId);

    public decimal GetTotalProvidedServicesCost([Service] ServiceRepository repo)
        => repo.CalculateTotalProvidedServicesCost();

    public decimal GetTotalDebt([Service] ServiceRepository repo)
        => repo.CalculateTotalDebt();

    public List<Teacher> GetAllTeachers([Service] TeacherRepository repo)
        => repo.GetAllTeachers();

    public Child? GetChildCard([Service] ChildRepository repo, int childId)
        => repo.GetChildCard(childId);

    public Teacher? GetTeacherCard([Service] TeacherRepository repo, int teacherId)
        => repo.GetTeacherCard(teacherId);

    public List<Payment> GetChildCompletedPayments([Service] ChildRepository repo, int childId)
        => repo.GetCompletedPaymentsByChild(childId);

    public List<ChildDebtDto> GetChildDebts([Service] ChildRepository repo, int childId)
        => repo.GetDebtsByChild(childId);

    public decimal GetTotalCostByService([Service] ServiceRepository repo, int serviceId)
        => repo.CalculateTotalCostByService(serviceId);
}
