using System;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Threading.Tasks;
using HRSystem.Employees;
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Domain.Repositories;

namespace HRSystem.Leaves
{
    public class EmployeeLeaveBalanceAppService : HRSystemAppService, IEmployeeLeaveBalanceAppService
    {
        private readonly IRepository<EmployeeLeaveBalance, Guid> _repository;
        private readonly IRepository<Employee, Guid> _employeeRepository;

        public EmployeeLeaveBalanceAppService(
            IRepository<EmployeeLeaveBalance, Guid> repository,
            IRepository<Employee, Guid> employeeRepository)
        {
            _repository = repository;
            _employeeRepository = employeeRepository;
        }

        public async Task<EmployeeLeaveBalanceDto> GetAsync(Guid id)
        {
            var entity = await _repository.GetAsync(id);
            return MapToDto(entity);
        }

        public async Task<PagedResultDto<EmployeeLeaveBalanceDto>> GetListAsync(GetEmployeeLeaveBalanceListInput input)
        {
            var queryable = await _repository.GetQueryableAsync();

            if (input.EmployeeId.HasValue)
            {
                queryable = queryable.Where(x => x.EmployeeId == input.EmployeeId.Value);
            }

            if (input.LeaveType.HasValue)
            {
                queryable = queryable.Where(x => x.LeaveType == input.LeaveType.Value);
            }

            if (input.Year.HasValue)
            {
                queryable = queryable.Where(x => x.Year == input.Year.Value);
            }

            var totalCount = await AsyncExecuter.CountAsync(queryable);

            var sorting = string.IsNullOrWhiteSpace(input.Sorting) ? $"{nameof(EmployeeLeaveBalance.Year)} desc" : input.Sorting;

            var items = await AsyncExecuter.ToListAsync(
                queryable.OrderBy(sorting).Skip(input.SkipCount).Take(input.MaxResultCount)
            );

            return new PagedResultDto<EmployeeLeaveBalanceDto>(
                totalCount,
                items.Select(MapToDto).ToList()
            );
        }

        public async Task<EmployeeLeaveBalanceDto> CreateAsync(CreateUpdateEmployeeLeaveBalanceDto input)
        {
            var employee = await _employeeRepository.FindAsync(input.EmployeeId);
            if (employee == null)
            {
                throw new UserFriendlyException("Employee not found.");
            }

            var existing = await _repository.FirstOrDefaultAsync(x =>
                x.EmployeeId == input.EmployeeId &&
                x.LeaveType == input.LeaveType &&
                x.Year == input.Year);

            if (existing != null)
            {
                throw new UserFriendlyException("A balance already exists for this employee, leave type and year.");
            }

            var balance = new EmployeeLeaveBalance(
                GuidGenerator.Create(),
                CurrentTenant.Id,
                input.EmployeeId,
                input.LeaveType,
                input.Year,
                input.TotalDays
            );

            await _repository.InsertAsync(balance, autoSave: true);

            return MapToDto(balance);
        }

        public async Task<EmployeeLeaveBalanceDto> UpdateAsync(Guid id, CreateUpdateEmployeeLeaveBalanceDto input)
        {
            var balance = await _repository.GetAsync(id);

            if (input.TotalDays < balance.UsedDays)
            {
                throw new UserFriendlyException($"Total days cannot be less than used days ({balance.UsedDays}).");
            }

            balance.TotalDays = input.TotalDays;

            await _repository.UpdateAsync(balance, autoSave: true);

            return MapToDto(balance);
        }

        public async Task DeleteAsync(Guid id)
        {
            var balance = await _repository.GetAsync(id);
            if (balance.UsedDays > 0)
            {
                throw new UserFriendlyException("Cannot delete a balance that has used days.");
            }
            await _repository.DeleteAsync(id);
        }

        private static EmployeeLeaveBalanceDto MapToDto(EmployeeLeaveBalance entity)
        {
            return new EmployeeLeaveBalanceDto
            {
                Id = entity.Id,
                EmployeeId = entity.EmployeeId,
                LeaveType = entity.LeaveType,
                Year = entity.Year,
                TotalDays = entity.TotalDays,
                UsedDays = entity.UsedDays,
                RemainingDays = entity.RemainingDays,
                CreationTime = entity.CreationTime,
                CreatorId = entity.CreatorId,
                LastModificationTime = entity.LastModificationTime,
                LastModifierId = entity.LastModifierId,
                IsDeleted = entity.IsDeleted,
                DeleterId = entity.DeleterId,
                DeletionTime = entity.DeletionTime
            };
        }
    }
}
