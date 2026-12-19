using Faker;
using Kindergarten.DataAccess.Entity;

namespace Kindergarten.DataAccess.Data;

public static class DataSeeder
{
    public static void SeedData(AppDbContext db)
    {
        if (db.Teachers.Any()) return;

        var rnd = new Random();

        var teachers = new List<Teacher>
        {
            new() { FullName = "Смирнова Елена Викторовна", Specialization = "Логопед-дефектолог", Phone = "+7-900-111-22-33", ExperienceYears = 12 },
            new() { FullName = "Козлов Дмитрий Андреевич", Specialization = "Тренер по плаванию", Phone = "+7-900-222-33-44", ExperienceYears = 8 },
            new() { FullName = "Волкова Анна Сергеевна", Specialization = "Педагог английского языка", Phone = "+7-900-333-44-55", ExperienceYears = 6 }
        };
        db.Teachers.AddRange(teachers);
        db.SaveChanges();

        var services = new List<PaidService>
        {
            new() { Title = "Индивидуальные занятия с логопедом", Description = "Коррекция речи, 8 занятий в месяц", PricePerMonth = 4000m, TeacherId = teachers[0].TeacherId },
            new() { Title = "Обучение плаванию в бассейне", Description = "Оздоровительное плавание, 2 раза в неделю", PricePerMonth = 3500m, TeacherId = teachers[1].TeacherId },
            new() { Title = "Английский для малышей", Description = "Игровой английский язык", PricePerMonth = 3000m, TeacherId = teachers[2].TeacherId }
        };
        db.PaidServices.AddRange(services);
        db.SaveChanges();

        var children = new List<Child>();
        string[] groups = ["Солнышко", "Ромашка", "Звездочки"];
        for (int i = 0; i < 10; i++)
        {
            children.Add(new Child
            {
                FullName = Name.FullName(),
                Age = rnd.Next(3, 7),
                GroupName = groups[rnd.Next(groups.Length)],
                ParentFullName = Name.FullName(),
                ParentPhone = Phone.Number()
            });
        }
        db.Children.AddRange(children);
        db.SaveChanges();

        foreach (var child in children)
        {
            var service = services[rnd.Next(services.Count)];
            int months = rnd.Next(1, 4);
            decimal charged = service.PricePerMonth * months;

            db.ServiceEnrollments.Add(new ServiceEnrollment
            {
                ChildId = child.ChildId,
                ServiceId = service.ServiceId,
                StartDate = DateTime.UtcNow.AddMonths(-months),
                MonthsCount = months,
                TotalCharged = charged
            });

            decimal paidAmount = (child.ChildId % 2 == 0) ? charged : service.PricePerMonth;

            db.Payments.Add(new Payment
            {
                ChildId = child.ChildId,
                ServiceId = service.ServiceId,
                Amount = paidAmount,
                PaymentDate = DateTime.UtcNow.AddDays(-rnd.Next(1, 20)),
                IsPaid = true
            });
        }
        db.SaveChanges();
    }
}
