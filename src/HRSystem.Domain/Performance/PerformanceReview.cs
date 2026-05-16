using System;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace HRSystem.Performance
{
    public class PerformanceReview : FullAuditedAggregateRoot<Guid>, IMultiTenant
    {
        public Guid? TenantId { get; set; }

        public Guid EmployeeId { get; set; }

        public Guid ReviewerId { get; set; }

        public int Year { get; set; }

        public int OverallRating { get; set; }

        public string Comments { get; set; }

        public string Strengths { get; set; }

        public string Weaknesses { get; set; }

        public DateTime ReviewDate { get; set; }

        protected PerformanceReview() { }

        public PerformanceReview(
            Guid id,
            Guid? tenantId,
            Guid employeeId,
            Guid reviewerId,
            int year,
            int overallRating,
            string comments,
            string strengths,
            string weaknesses,
            DateTime reviewDate)
            : base(id)
        {
            TenantId = tenantId;
            EmployeeId = employeeId;
            ReviewerId = reviewerId;
            Year = year;
            OverallRating = overallRating;
            Comments = comments;
            Strengths = strengths;
            Weaknesses = weaknesses;
            ReviewDate = reviewDate;
        }
    }
}
