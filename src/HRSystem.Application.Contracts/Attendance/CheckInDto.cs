using System;
using System.ComponentModel.DataAnnotations;

namespace HRSystem.Attendances
{
    public class CheckInDto
    {
        [Required]
        public Guid EmployeeId { get; set; }
    }
}
