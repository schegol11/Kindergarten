using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Kindergarten.DataAccess.Entity;

public class Payment
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int PaymentId { get; set; }

    public int ChildId { get; set; }
    public Child Child { get; set; } = null!;

    public int ServiceId { get; set; }
    public PaidService Service { get; set; } = null!;

    public decimal Amount { get; set; }
    public DateTime PaymentDate { get; set; }
    public bool IsPaid { get; set; }
}
