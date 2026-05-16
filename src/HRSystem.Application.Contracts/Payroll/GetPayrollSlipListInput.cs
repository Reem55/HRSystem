using System;
using Volo.Abp.Application.Dtos;

namespace HRSystem.Payroll
{
    public class GetPayrollSlipListInput : PagedAndSortedResultRequestDto
    {
        public Guid? EmployeeId { get; set; }
        public int? Year { get; set; }
        public int? Month { get; set; }
    }
}
