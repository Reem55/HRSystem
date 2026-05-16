using System;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace HRSystem.Leaves
{
    public class EmployeeLeaveBalance : FullAuditedAggregateRoot<Guid>, IMultiTenant
    {
        public Guid? TenantId { get; set; }

        public Guid EmployeeId { get; set; }

        public LeaveType LeaveType { get; set; }

        public int Year { get; set; }

        public int TotalDays { get; set; }

        public int UsedDays { get; set; }

        public int RemainingDays => TotalDays - UsedDays;

        protected EmployeeLeaveBalance() { }

        public EmployeeLeaveBalance(
            Guid id,
            Guid? tenantId,
            Guid employeeId,
            LeaveType leaveType,
            int year,
            int totalDays,
            int usedDays = 0)
            : base(id)
        {
            TenantId = tenantId;
            EmployeeId = employeeId;
            LeaveType = leaveType;
            Year = year;
            TotalDays = totalDays;
            UsedDays = usedDays;
        }
    }
}
