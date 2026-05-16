using System;
using Volo.Abp.Application.Dtos;

namespace HRSystem.Leaves
{
    public class LeaveRequestDto : FullAuditedEntityDto<Guid>
    {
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
    }
}
