using Volo.Abp.Application.Dtos;

namespace HRSystem.Departments
{
    public class GetDepartmentListInput : PagedAndSortedResultRequestDto
    {
        public string Filter { get; set; }
    }
}
