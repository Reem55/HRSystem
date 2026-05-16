using System;
using Volo.Abp.Application.Dtos;

namespace HRSystem.Payroll
{
    public class PayrollSlipDto : FullAuditedEntityDto<Guid>
    {
        public Guid EmployeeId { get; set; }
        public int Year { get; set; }
        public int Month { get; set; }
        public decimal BasicSalary { get; set; }
        public decimal TotalAllowances { get; set; }
        public decimal TotalDeductions { get; set; }
        public decimal NetSalary { get; set; }
    }
}
