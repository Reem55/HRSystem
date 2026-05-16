using System;
using Volo.Abp.Application.Dtos;

namespace HRSystem.Positions
{
    public class GetPositionListInput : PagedAndSortedResultRequestDto
    {
        public string Filter { get; set; }
        public Guid? DepartmentId { get; set; }
    }
}
