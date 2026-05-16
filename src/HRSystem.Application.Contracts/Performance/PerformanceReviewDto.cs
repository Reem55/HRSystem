using System;
using Volo.Abp.Application.Dtos;

namespace HRSystem.Performance
{
    public class PerformanceReviewDto : FullAuditedEntityDto<Guid>
    {
        public Guid EmployeeId { get; set; }
        public Guid ReviewerId { get; set; }
        public int Year { get; set; }
        public int OverallRating { get; set; }
        public string Comments { get; set; }
        public string Strengths { get; set; }
        public string Weaknesses { get; set; }
        public DateTime ReviewDate { get; set; }
    }
}
