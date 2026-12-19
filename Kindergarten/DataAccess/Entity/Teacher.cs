using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Kindergarten.DataAccess.Entity;

public class Teacher
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int TeacherId { get; set; }

    [Required]
    public string FullName { get; set; } = string.Empty;

    [Required]
    public string Specialization { get; set; } = string.Empty;

    public string Phone { get; set; } = string.Empty;
    public int ExperienceYears { get; set; }

    public ICollection<PaidService> Services { get; set; } = new List<PaidService>();
}
