using System;
using System.ComponentModel.DataAnnotations;

namespace HRSystem.Performance
{
    public class CreateUpdatePerformanceReviewDto
    {
        [Required]
        public Guid EmployeeId { get; set; }

        [Required]
        public Guid ReviewerId { get; set; }

        [Required]
        [Range(2000, 2100)]
        public int Year { get; set; }

        [Required]
        [Range(1, 5)]
        public int OverallRating { get; set; }

        [StringLength(2000)]
        public string Comments { get; set; }

        [StringLength(2000)]
        public string Strengths { get; set; }

        [StringLength(2000)]
        public string Weaknesses { get; set; }

        [Required]
        public DateTime ReviewDate { get; set; }
    }
}
