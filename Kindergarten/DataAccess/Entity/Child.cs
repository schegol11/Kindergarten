using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Kindergarten.DataAccess.Entity;

public class Child
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int ChildId { get; set; }

    [Required]
    public string FullName { get; set; } = string.Empty;

    public int Age { get; set; }
    public string GroupName { get; set; } = string.Empty;

    [Required]
    public string ParentFullName { get; set; } = string.Empty;

    [Required]
    public string ParentPhone { get; set; } = string.Empty;

    public ICollection<ServiceEnrollment> Enrollments { get; set; } = new List<ServiceEnrollment>();
    public ICollection<Payment> Payments { get; set; } = new List<Payment>();
}
