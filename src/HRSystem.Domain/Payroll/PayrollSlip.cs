using System;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace HRSystem.Payroll
{
    public class PayrollSlip : FullAuditedAggregateRoot<Guid>, IMultiTenant
    {
        public Guid? TenantId { get; set; }

        public Guid EmployeeId { get; set; }

        public int Year { get; set; }

        public int Month { get; set; }

        public decimal BasicSalary { get; set; }

        public decimal TotalAllowances { get; set; }

        public decimal TotalDeductions { get; set; }

        public decimal NetSalary => BasicSalary + TotalAllowances - TotalDeductions;

        protected PayrollSlip() { }

        public PayrollSlip(
            Guid id,
            Guid? tenantId,
            Guid employeeId,
            int year,
            int month,
            decimal basicSalary,
            decimal totalAllowances,
            decimal totalDeductions)
            : base(id)
        {
            TenantId = tenantId;
            EmployeeId = employeeId;
            Year = year;
            Month = month;
            BasicSalary = basicSalary;
            TotalAllowances = totalAllowances;
            TotalDeductions = totalDeductions;
        }
    }
}
