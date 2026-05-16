using System;
using System.ComponentModel.DataAnnotations;

namespace HRSystem.Departments
{
    public class CreateUpdateDepartmentDto
    {
        [Required]
        [StringLength(150)]
        public string Name { get; set; }

        [Required]
        [StringLength(50)]
        public string Code { get; set; }

        [StringLength(500)]
        public string Description { get; set; }

        public Guid? ManagerId { get; set; }

        public Guid? ParentDepartmentId { get; set; }
    }
}
