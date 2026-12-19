using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Kindergarten.DataAccess.Entity;

public class ServiceEnrollment
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int EnrollmentId { get; set; }

    public int ChildId { get; set; }
    public Child Child { get; set; } = null!;

    public int ServiceId { get; set; }
    public PaidService Service { get; set; } = null!;

    public DateTime StartDate { get; set; }
    public int MonthsCount { get; set; } = 1;
    public decimal TotalCharged { get; set; }
}
