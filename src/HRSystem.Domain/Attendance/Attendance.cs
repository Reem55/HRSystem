using System;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace HRSystem.Attendances
{
    public class Attendance : FullAuditedAggregateRoot<Guid>, IMultiTenant
    {
        public Guid? TenantId { get; set; }

        public Guid EmployeeId { get; set; }

        public DateTime Date { get; set; }

        public DateTime? CheckInTime { get; set; }

        public DateTime? CheckOutTime { get; set; }

        public decimal WorkedHours { get; set; }

        protected Attendance() { }

        public Attendance(Guid id, Guid? tenantId, Guid employeeId, DateTime date)
            : base(id)
        {
            TenantId = tenantId;
            EmployeeId = employeeId;
            Date = date.Date;
        }
    }
}
