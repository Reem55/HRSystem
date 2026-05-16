using System;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace HRSystem.Departments
{
    public class Department : FullAuditedAggregateRoot<Guid>, IMultiTenant
    {
        public Guid? TenantId { get; set; }

        public string Name { get; set; }

        public string Code { get; set; }

        public string Description { get; set; }

        public Guid? ManagerId { get; set; }

        public Guid? ParentDepartmentId { get; set; }

        protected Department() { }

        public Department(Guid id, Guid? tenantId, string name, string code, string description, Guid? managerId, Guid? parentDepartmentId)
            : base(id)
        {
            TenantId = tenantId;
            Name = name;
            Code = code;
            Description = description;
            ManagerId = managerId;
            ParentDepartmentId = parentDepartmentId;
        }
    }
}
