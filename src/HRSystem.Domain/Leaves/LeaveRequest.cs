using System;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace HRSystem.Leaves
{
    public class LeaveRequest : FullAuditedAggregateRoot<Guid>, IMultiTenant
    {
        public Guid? TenantId { get; set; }

        public Guid EmployeeId { get; set; }

        public LeaveType LeaveType { get; set; }

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        public int TotalDays { get; set; }

        public string Reason { get; set; }

        public LeaveStatus Status { get; set; }

        public Guid? ApprovedByUserId { get; set; }

        public DateTime? ApprovalDate { get; set; }

        public string ApprovalNotes { get; set; }

        protected LeaveRequest() { }

        public LeaveRequest(
            Guid id,
            Guid? tenantId,
            Guid employeeId,
            LeaveType leaveType,
            DateTime startDate,
            DateTime endDate,
            int totalDays,
            string reason)
            : base(id)
        {
            TenantId = tenantId;
            EmployeeId = employeeId;
            LeaveType = leaveType;
            StartDate = startDate;
            EndDate = endDate;
            TotalDays = totalDays;
            Reason = reason;
            Status = LeaveStatus.Pending;
        }
    }
}
