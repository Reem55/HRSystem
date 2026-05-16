using System;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Threading.Tasks;
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Domain.Repositories;

namespace HRSystem.Departments
{
    public class DepartmentAppService : HRSystemAppService, IDepartmentAppService
    {
        private readonly IRepository<Department, Guid> _repository;

        public DepartmentAppService(IRepository<Department, Guid> repository)
        {
            _repository = repository;
        }

        public async Task<DepartmentDto> GetAsync(Guid id)
        {
            var entity = await _repository.GetAsync(id);
            return ObjectMapper.Map<Department, DepartmentDto>(entity);
        }

        public async Task<PagedResultDto<DepartmentDto>> GetListAsync(GetDepartmentListInput input)
        {
            var queryable = await _repository.GetQueryableAsync();

            if (!string.IsNullOrWhiteSpace(input.Filter))
            {
                queryable = queryable.Where(x => x.Name.Contains(input.Filter) || x.Code.Contains(input.Filter));
            }

            var totalCount = await AsyncExecuter.CountAsync(queryable);

            var sorting = string.IsNullOrWhiteSpace(input.Sorting) ? nameof(Department.Name) : input.Sorting;

            var items = await AsyncExecuter.ToListAsync(
                queryable.OrderBy(sorting).Skip(input.SkipCount).Take(input.MaxResultCount)
            );

            return new PagedResultDto<DepartmentDto>(
                totalCount,
                items.Select(x => ObjectMapper.Map<Department, DepartmentDto>(x)).ToList()
            );
        }

        public async Task<DepartmentDto> CreateAsync(CreateUpdateDepartmentDto input)
        {
            var existing = await _repository.FirstOrDefaultAsync(x => x.Code == input.Code);
            if (existing != null)
            {
                throw new UserFriendlyException("Department code already exists.");
            }

            var department = new Department(
                GuidGenerator.Create(),
                CurrentTenant.Id,
                input.Name,
                input.Code,
                input.Description,
                input.ManagerId,
                input.ParentDepartmentId
            );

            await _repository.InsertAsync(department, autoSave: true);

            return ObjectMapper.Map<Department, DepartmentDto>(department);
        }

        public async Task<DepartmentDto> UpdateAsync(Guid id, CreateUpdateDepartmentDto input)
        {
            var department = await _repository.GetAsync(id);

            if (department.Code != input.Code)
            {
                var existing = await _repository.FirstOrDefaultAsync(x => x.Code == input.Code && x.Id != id);
                if (existing != null)
                {
                    throw new UserFriendlyException("Department code already exists.");
                }
            }

            department.Name = input.Name;
            department.Code = input.Code;
            department.Description = input.Description;
            department.ManagerId = input.ManagerId;
            department.ParentDepartmentId = input.ParentDepartmentId;

            await _repository.UpdateAsync(department, autoSave: true);

            return ObjectMapper.Map<Department, DepartmentDto>(department);
        }

        public async Task DeleteAsync(Guid id)
        {
            await _repository.DeleteAsync(id);
        }
    }
}
