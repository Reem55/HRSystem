using System;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Threading.Tasks;
using HRSystem.Positions;
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Identity;

namespace HRSystem.Employees
{
    public class EmployeeAppService : HRSystemAppService, IEmployeeAppService
    {
        private readonly IRepository<Employee, Guid> _repository;
        private readonly IRepository<Position, Guid> _positionRepository;
        private readonly IIdentityUserRepository _userRepository;

        public EmployeeAppService(
            IRepository<Employee, Guid> repository,
            IRepository<Position, Guid> positionRepository,
            IIdentityUserRepository userRepository)
        {
            _repository = repository;
            _positionRepository = positionRepository;
            _userRepository = userRepository;
        }

        public async Task<EmployeeDto> GetAsync(Guid id)
        {
            var entity = await _repository.GetAsync(id);
            return ObjectMapper.Map<Employee, EmployeeDto>(entity);
        }

        public async Task<PagedResultDto<EmployeeDto>> GetListAsync(GetEmployeeListInput input)
        {
            var queryable = await _repository.GetQueryableAsync();

            if (input.PositionId.HasValue)
            {
                queryable = queryable.Where(x => x.PositionId == input.PositionId.Value);
            }

            if (input.Status.HasValue)
            {
                queryable = queryable.Where(x => x.Status == input.Status.Value);
            }

            if (input.EmploymentType.HasValue)
            {
                queryable = queryable.Where(x => x.EmploymentType == input.EmploymentType.Value);
            }

            if (!string.IsNullOrWhiteSpace(input.Filter))
            {
                queryable = queryable.Where(x =>
                    x.FullName.Contains(input.Filter) ||
                    x.EmployeeCode.Contains(input.Filter) ||
                    x.Email.Contains(input.Filter));
            }

            var totalCount = await AsyncExecuter.CountAsync(queryable);

            var sorting = string.IsNullOrWhiteSpace(input.Sorting) ? nameof(Employee.FullName) : input.Sorting;

            var items = await AsyncExecuter.ToListAsync(
                queryable.OrderBy(sorting).Skip(input.SkipCount).Take(input.MaxResultCount)
            );

            return new PagedResultDto<EmployeeDto>(
                totalCount,
                items.Select(x => ObjectMapper.Map<Employee, EmployeeDto>(x)).ToList()
            );
        }

        public async Task<EmployeeDto> CreateAsync(CreateUpdateEmployeeDto input)
        {
            await ValidateInput(input, null);

            var employee = new Employee(
                GuidGenerator.Create(),
                CurrentTenant.Id,
                input.UserId,
                input.EmployeeCode,
                input.FullName,
                input.Email,
                input.Phone,
                input.PositionId,
                input.HireDate,
                input.Status,
                input.EmploymentType,
                input.BasicSalary,
                input.TerminationDate,
                input.Notes
            );

            await _repository.InsertAsync(employee, autoSave: true);

            return ObjectMapper.Map<Employee, EmployeeDto>(employee);
        }

        public async Task<EmployeeDto> UpdateAsync(Guid id, CreateUpdateEmployeeDto input)
        {
            var employee = await _repository.GetAsync(id);

            await ValidateInput(input, id);

            employee.UserId = input.UserId;
            employee.EmployeeCode = input.EmployeeCode;
            employee.FullName = input.FullName;
            employee.Email = input.Email;
            employee.Phone = input.Phone;
            employee.PositionId = input.PositionId;
            employee.HireDate = input.HireDate;
            employee.Status = input.Status;
            employee.EmploymentType = input.EmploymentType;
            employee.BasicSalary = input.BasicSalary;
            employee.TerminationDate = input.TerminationDate;
            employee.Notes = input.Notes;

            await _repository.UpdateAsync(employee, autoSave: true);

            return ObjectMapper.Map<Employee, EmployeeDto>(employee);
        }

        public async Task DeleteAsync(Guid id)
        {
            await _repository.DeleteAsync(id);
        }

        private async Task ValidateInput(CreateUpdateEmployeeDto input, Guid? currentId)
        {
            var user = await _userRepository.FindAsync(input.UserId);
            if (user == null)
            {
                throw new UserFriendlyException("User not found.");
            }

            var position = await _positionRepository.FindAsync(input.PositionId);
            if (position == null)
            {
                throw new UserFriendlyException("Position not found.");
            }

            var duplicateCode = await _repository.FirstOrDefaultAsync(x =>
                x.EmployeeCode == input.EmployeeCode && (currentId == null || x.Id != currentId.Value));
            if (duplicateCode != null)
            {
                throw new UserFriendlyException("Employee code already exists.");
            }

            var duplicateUser = await _repository.FirstOrDefaultAsync(x =>
                x.UserId == input.UserId && (currentId == null || x.Id != currentId.Value));
            if (duplicateUser != null)
            {
                throw new UserFriendlyException("This user is already linked to another employee.");
            }

            if (input.TerminationDate.HasValue && input.TerminationDate.Value < input.HireDate)
            {
                throw new UserFriendlyException("Termination date cannot be before hire date.");
            }

            if (input.BasicSalary < 0)
            {
                throw new UserFriendlyException("Basic salary cannot be negative.");
            }
        }
    }
}
