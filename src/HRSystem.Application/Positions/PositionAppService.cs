using System;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Threading.Tasks;
using HRSystem.Departments;
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Domain.Repositories;

namespace HRSystem.Positions
{
    public class PositionAppService : HRSystemAppService, IPositionAppService
    {
        private readonly IRepository<Position, Guid> _repository;
        private readonly IRepository<Department, Guid> _departmentRepository;

        public PositionAppService(
            IRepository<Position, Guid> repository,
            IRepository<Department, Guid> departmentRepository)
        {
            _repository = repository;
            _departmentRepository = departmentRepository;
        }

        public async Task<PositionDto> GetAsync(Guid id)
        {
            var entity = await _repository.GetAsync(id);
            return ObjectMapper.Map<Position, PositionDto>(entity);
        }

        public async Task<PagedResultDto<PositionDto>> GetListAsync(GetPositionListInput input)
        {
            var queryable = await _repository.GetQueryableAsync();

            if (input.DepartmentId.HasValue)
            {
                queryable = queryable.Where(x => x.DepartmentId == input.DepartmentId.Value);
            }

            if (!string.IsNullOrWhiteSpace(input.Filter))
            {
                queryable = queryable.Where(x => x.Title.Contains(input.Filter) || x.Code.Contains(input.Filter));
            }

            var totalCount = await AsyncExecuter.CountAsync(queryable);

            var sorting = string.IsNullOrWhiteSpace(input.Sorting) ? nameof(Position.Title) : input.Sorting;

            var items = await AsyncExecuter.ToListAsync(
                queryable.OrderBy(sorting).Skip(input.SkipCount).Take(input.MaxResultCount)
            );

            return new PagedResultDto<PositionDto>(
                totalCount,
                items.Select(x => ObjectMapper.Map<Position, PositionDto>(x)).ToList()
            );
        }

        public async Task<PositionDto> CreateAsync(CreateUpdatePositionDto input)
        {
            var department = await _departmentRepository.FindAsync(input.DepartmentId);
            if (department == null)
            {
                throw new UserFriendlyException("Department not found.");
            }

            var existing = await _repository.FirstOrDefaultAsync(x => x.Code == input.Code);
            if (existing != null)
            {
                throw new UserFriendlyException("Position code already exists.");
            }

            if (input.MinSalary.HasValue && input.MaxSalary.HasValue && input.MinSalary > input.MaxSalary)
            {
                throw new UserFriendlyException("Min salary cannot be greater than max salary.");
            }

            var position = new Position(
                GuidGenerator.Create(),
                CurrentTenant.Id,
                input.Title,
                input.Code,
                input.Description,
                input.DepartmentId,
                input.MinSalary,
                input.MaxSalary
            );

            await _repository.InsertAsync(position, autoSave: true);

            return ObjectMapper.Map<Position, PositionDto>(position);
        }

        public async Task<PositionDto> UpdateAsync(Guid id, CreateUpdatePositionDto input)
        {
            var position = await _repository.GetAsync(id);

            if (position.DepartmentId != input.DepartmentId)
            {
                var department = await _departmentRepository.FindAsync(input.DepartmentId);
                if (department == null)
                {
                    throw new UserFriendlyException("Department not found.");
                }
            }

            if (position.Code != input.Code)
            {
                var existing = await _repository.FirstOrDefaultAsync(x => x.Code == input.Code && x.Id != id);
                if (existing != null)
                {
                    throw new UserFriendlyException("Position code already exists.");
                }
            }

            if (input.MinSalary.HasValue && input.MaxSalary.HasValue && input.MinSalary > input.MaxSalary)
            {
                throw new UserFriendlyException("Min salary cannot be greater than max salary.");
            }

            position.Title = input.Title;
            position.Code = input.Code;
            position.Description = input.Description;
            position.DepartmentId = input.DepartmentId;
            position.MinSalary = input.MinSalary;
            position.MaxSalary = input.MaxSalary;

            await _repository.UpdateAsync(position, autoSave: true);

            return ObjectMapper.Map<Position, PositionDto>(position);
        }

        public async Task DeleteAsync(Guid id)
        {
            await _repository.DeleteAsync(id);
        }
    }
}
