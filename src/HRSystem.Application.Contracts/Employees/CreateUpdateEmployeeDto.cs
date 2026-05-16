using System;
using System.ComponentModel.DataAnnotations;

namespace HRSystem.Employees
{
    public class CreateUpdateEmployeeDto
    {
        [Required]
        public Guid UserId { get; set; }

        [Required]
        [StringLength(50)]
        public string EmployeeCode { get; set; }

        [Required]
        [StringLength(200)]
        public string FullName { get; set; }

        [StringLength(150)]
        [EmailAddress]
        public string Email { get; set; }

        [StringLength(30)]
        public string Phone { get; set; }

        [Required]
        public Guid PositionId { get; set; }

        [Required]
        public DateTime HireDate { get; set; }

        public EmployeeStatus Status { get; set; }

        public EmploymentType EmploymentType { get; set; }

        public decimal BasicSalary { get; set; }

        public DateTime? TerminationDate { get; set; }

        [StringLength(1000)]
        public string Notes { get; set; }
    }
}
