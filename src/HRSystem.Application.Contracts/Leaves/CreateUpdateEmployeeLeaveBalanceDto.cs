using System;
using System.ComponentModel.DataAnnotations;

namespace HRSystem.Leaves
{
    public class CreateUpdateEmployeeLeaveBalanceDto
    {
        [Required]
        public Guid EmployeeId { get; set; }

        [Required]
        public LeaveType LeaveType { get; set; }

        [Required]
        [Range(2000, 2100)]
        public int Year { get; set; }

        [Required]
        [Range(0, 365)]
        public int TotalDays { get; set; }
    }
}
