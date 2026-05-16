using System;
using System.ComponentModel.DataAnnotations;

namespace HRSystem.Positions
{
    public class CreateUpdatePositionDto
    {
        [Required]
        [StringLength(150)]
        public string Title { get; set; }

        [Required]
        [StringLength(50)]
        public string Code { get; set; }

        [StringLength(500)]
        public string Description { get; set; }

        [Required]
        public Guid DepartmentId { get; set; }

        public decimal? MinSalary { get; set; }

        public decimal? MaxSalary { get; set; }
    }
}
