using System;
using System.ComponentModel.DataAnnotations;

namespace HRSystem.Payroll
{
    public class CreateUpdatePayrollSlipDto
    {
        [Required]
        public Guid EmployeeId { get; set; }

        [Required]
        [Range(2000, 2100)]
        public int Year { get; set; }

        [Required]
        [Range(1, 12)]
        public int Month { get; set; }

        [Required]
        [Range(0, double.MaxValue)]
        public decimal BasicSalary { get; set; }

        [Range(0, double.MaxValue)]
        public decimal TotalAllowances { get; set; }

        [Range(0, double.MaxValue)]
        public decimal TotalDeductions { get; set; }
    }
}
