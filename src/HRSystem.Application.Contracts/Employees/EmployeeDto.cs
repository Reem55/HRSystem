using System;
using Volo.Abp.Application.Dtos;

namespace HRSystem.Employees
{
    public class EmployeeDto : FullAuditedEntityDto<Guid>
    {
        public Guid UserId { get; set; }
        public string EmployeeCode { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public Guid PositionId { get; set; }
        public DateTime HireDate { get; set; }
        public EmployeeStatus Status { get; set; }
        public EmploymentType EmploymentType { get; set; }
        public decimal BasicSalary { get; set; }
        public DateTime? TerminationDate { get; set; }
        public string Notes { get; set; }
    }
}
