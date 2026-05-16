using System;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace HRSystem.Positions
{
    public class Position : FullAuditedAggregateRoot<Guid>, IMultiTenant
    {
        public Guid? TenantId { get; set; }

        public string Title { get; set; }

        public string Code { get; set; }

        public string Description { get; set; }

        public Guid DepartmentId { get; set; }

        public decimal? MinSalary { get; set; }

        public decimal? MaxSalary { get; set; }

        protected Position() { }

        public Position(Guid id, Guid? tenantId, string title, string code, string description, Guid departmentId, decimal? minSalary, decimal? maxSalary)
            : base(id)
        {
            TenantId = tenantId;
            Title = title;
            Code = code;
            Description = description;
            DepartmentId = departmentId;
            MinSalary = minSalary;
            MaxSalary = maxSalary;
        }
    }
}
