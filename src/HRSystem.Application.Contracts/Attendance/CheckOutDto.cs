using System;
using System.ComponentModel.DataAnnotations;

namespace HRSystem.Attendances
{
    public class CheckOutDto
    {
        [Required]
        public Guid EmployeeId { get; set; }
    }
}
