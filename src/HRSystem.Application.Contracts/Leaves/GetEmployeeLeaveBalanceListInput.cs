using System;
using Volo.Abp.Application.Dtos;

namespace HRSystem.Leaves
{
    public class GetEmployeeLeaveBalanceListInput : PagedAndSortedResultRequestDto
    {
        public Guid? EmployeeId { get; set; }
        public LeaveType? LeaveType { get; set; }
        public int? Year { get; set; }
    }
}
