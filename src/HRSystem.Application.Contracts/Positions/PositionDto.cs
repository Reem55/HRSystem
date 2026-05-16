using System;
using Volo.Abp.Application.Dtos;

namespace HRSystem.Positions
{
    public class PositionDto : FullAuditedEntityDto<Guid>
    {
        public string Title { get; set; }
        public string Code { get; set; }
        public string Description { get; set; }
        public Guid DepartmentId { get; set; }
        public decimal? MinSalary { get; set; }
        public decimal? MaxSalary { get; set; }
    }
}
