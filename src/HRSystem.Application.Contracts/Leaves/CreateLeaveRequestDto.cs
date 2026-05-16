using System;
using System.ComponentModel.DataAnnotations;

namespace HRSystem.Leaves
{
    public class CreateLeaveRequestDto
    {
        [Required]
        public Guid EmployeeId { get; set; }

        [Required]
        public LeaveType LeaveType { get; set; }

        [Required]
        public DateTime StartDate { get; set; }

        [Required]
        public DateTime EndDate { get; set; }

        [StringLength(1000)]
        public string Reason { get; set; }
    }
}
