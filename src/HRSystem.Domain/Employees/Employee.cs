using System;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace HRSystem.Employees
{
    public class Employee : FullAuditedAggregateRoot<Guid>, IMultiTenant
    {
        public Guid? TenantId { get; set; }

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

        protected Employee() { }

        public Employee(
            Guid id,
            Guid? tenantId,
            Guid userId,
            string employeeCode,
            string fullName,
            string email,
            string phone,
            Guid positionId,
            DateTime hireDate,
            EmployeeStatus status,
            EmploymentType employmentType,
            decimal basicSalary,
            DateTime? terminationDate,
            string notes)
            : base(id)
        {
            TenantId = tenantId;
            UserId = userId;
            EmployeeCode = employeeCode;
            FullName = fullName;
            Email = email;
            Phone = phone;
            PositionId = positionId;
            HireDate = hireDate;
            Status = status;
            EmploymentType = employmentType;
            BasicSalary = basicSalary;
            TerminationDate = terminationDate;
            Notes = notes;
        }
    }
}
