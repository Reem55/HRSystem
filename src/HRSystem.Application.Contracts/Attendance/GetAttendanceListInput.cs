using System;
using Volo.Abp.Application.Dtos;

namespace HRSystem.Attendances
{
    public class GetAttendanceListInput : PagedAndSortedResultRequestDto
    {
        public Guid? EmployeeId { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
    }
}
