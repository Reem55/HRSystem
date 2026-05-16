using System;
using Volo.Abp.Application.Dtos;

namespace HRSystem.Performance
{
    public class GetPerformanceReviewListInput : PagedAndSortedResultRequestDto
    {
        public Guid? EmployeeId { get; set; }
        public Guid? ReviewerId { get; set; }
        public int? Year { get; set; }
        public int? MinRating { get; set; }
    }
}
