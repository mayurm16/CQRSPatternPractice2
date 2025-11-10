using System.ComponentModel.DataAnnotations;

namespace CQRSPatternPractice2.Models
{
    public class Department
    {
        [Key]
        public int DeptId { get; set; }

        public string? DeptName { get; set; }

    }
}
