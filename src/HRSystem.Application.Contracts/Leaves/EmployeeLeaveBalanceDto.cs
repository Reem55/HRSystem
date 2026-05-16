using System;
using Volo.Abp.Application.Dtos;

namespace HRSystem.Leaves
{
    public class EmployeeLeaveBalanceDto : FullAuditedEntityDto<Guid>
    {
        public Guid EmployeeId { get; set; }
        public LeaveType LeaveType { get; set; }
        public int Year { get; set; }
        public int TotalDays { get; set; }
        public int UsedDays { get; set; }
        public int RemainingDays { get; set; }
    }
}
