using Kindergarten.DataAccess.DAO;
using Kindergarten.DataAccess.Entity;
using HotChocolate.Subscriptions;

namespace Kindergarten.DataAccess.Data;

public class Mutation
{
    public async Task<Teacher> CreateTeacher(
        [Service] TeacherRepository repo,
        string fullName, string specialization, string phone, int experienceYears)
    {
        var teacher = new Teacher
        {
            FullName = fullName,
            Specialization = specialization,
            Phone = phone,
            ExperienceYears = experienceYears
        };
        return await repo.CreateTeacher(teacher);
    }

    public async Task<PaidService> CreateService(
        [Service] ServiceRepository repo,
        [Service] ITopicEventSender eventSender,
        string title, string description, decimal pricePerMonth, int teacherId)
    {
        var service = new PaidService
        {
            Title = title,
            Description = description,
            PricePerMonth = pricePerMonth,
            TeacherId = teacherId
        };
        var created = await repo.CreateService(service);
        await eventSender.SendAsync("ServiceCreated", created);
        return created;
    }

    public async Task<Child> CreateChild(
        [Service] ChildRepository repo,
        string fullName, int age, string groupName, string parentFullName, string parentPhone)
    {
        var child = new Child
        {
            FullName = fullName,
            Age = age,
            GroupName = groupName,
            ParentFullName = parentFullName,
            ParentPhone = parentPhone
        };
        return await repo.CreateChild(child);
    }

    public async Task<ServiceEnrollment> EnrollChildToService(
        [Service] ServiceRepository repo,
        int childId, int serviceId, int monthsCount)
    {
        return await repo.EnrollChild(childId, serviceId, monthsCount);
    }

    public async Task<Payment> MakePayment(
        [Service] ChildRepository repo,
        [Service] ITopicEventSender eventSender,
        int childId, int serviceId, decimal amount)
    {
        var payment = await repo.AddPayment(childId, serviceId, amount);
        await eventSender.SendAsync("PaymentReceived", payment);
        return payment;
    }
}
