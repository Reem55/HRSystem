using System;
using Volo.Abp.Application.Dtos;

namespace HRSystem.Attendances
{
    public class AttendanceDto : FullAuditedEntityDto<Guid>
    {
        public Guid EmployeeId { get; set; }
        public DateTime Date { get; set; }
        public DateTime? CheckInTime { get; set; }
        public DateTime? CheckOutTime { get; set; }
        public decimal WorkedHours { get; set; }
    }
}
