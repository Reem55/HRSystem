using System;
using Volo.Abp.Application.Dtos;

namespace HRSystem.Leaves
{
    public class GetLeaveRequestListInput : PagedAndSortedResultRequestDto
    {
        public Guid? EmployeeId { get; set; }
        public LeaveType? LeaveType { get; set; }
        public LeaveStatus? Status { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
    }
}
