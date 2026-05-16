using System;
using Volo.Abp.Application.Dtos;

namespace HRSystem.Employees
{
    public class GetEmployeeListInput : PagedAndSortedResultRequestDto
    {
        public string Filter { get; set; }
        public Guid? PositionId { get; set; }
        public EmployeeStatus? Status { get; set; }
        public EmploymentType? EmploymentType { get; set; }
    }
}
