using System;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Threading.Tasks;
using HRSystem.Employees;
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Domain.Repositories;

namespace HRSystem.Payroll
{
    public class PayrollSlipAppService : HRSystemAppService, IPayrollSlipAppService
    {
        private readonly IRepository<PayrollSlip, Guid> _repository;
        private readonly IRepository<Employee, Guid> _employeeRepository;

        public PayrollSlipAppService(
            IRepository<PayrollSlip, Guid> repository,
            IRepository<Employee, Guid> employeeRepository)
        {
            _repository = repository;
            _employeeRepository = employeeRepository;
        }

        public async Task<PayrollSlipDto> GetAsync(Guid id)
        {
            var entity = await _repository.GetAsync(id);
            return MapToDto(entity);
        }

        public async Task<PagedResultDto<PayrollSlipDto>> GetListAsync(GetPayrollSlipListInput input)
        {
            var queryable = await _repository.GetQueryableAsync();

            if (input.EmployeeId.HasValue)
            {
                queryable = queryable.Where(x => x.EmployeeId == input.EmployeeId.Value);
            }

            if (input.Year.HasValue)
            {
                queryable = queryable.Where(x => x.Year == input.Year.Value);
            }

            if (input.Month.HasValue)
            {
                queryable = queryable.Where(x => x.Month == input.Month.Value);
            }

            var totalCount = await AsyncExecuter.CountAsync(queryable);

            var sorting = string.IsNullOrWhiteSpace(input.Sorting) ? $"{nameof(PayrollSlip.Year)} desc, {nameof(PayrollSlip.Month)} desc" : input.Sorting;

            var items = await AsyncExecuter.ToListAsync(
                queryable.OrderBy(sorting).Skip(input.SkipCount).Take(input.MaxResultCount)
            );

            return new PagedResultDto<PayrollSlipDto>(
                totalCount,
                items.Select(MapToDto).ToList()
            );
        }

        public async Task<PayrollSlipDto> CreateAsync(CreateUpdatePayrollSlipDto input)
        {
            var employee = await _employeeRepository.FindAsync(input.EmployeeId);
            if (employee == null)
            {
                throw new UserFriendlyException("Employee not found.");
            }

            var duplicate = await _repository.FirstOrDefaultAsync(x =>
                x.EmployeeId == input.EmployeeId && x.Year == input.Year && x.Month == input.Month);

            if (duplicate != null)
            {
                throw new UserFriendlyException("A payroll slip already exists for this employee in the selected month.");
            }

            var slip = new PayrollSlip(
                GuidGenerator.Create(),
                CurrentTenant.Id,
                input.EmployeeId,
                input.Year,
                input.Month,
                input.BasicSalary,
                input.TotalAllowances,
                input.TotalDeductions
            );

            await _repository.InsertAsync(slip, autoSave: true);

            return MapToDto(slip);
        }

        public async Task<PayrollSlipDto> UpdateAsync(Guid id, CreateUpdatePayrollSlipDto input)
        {
            var slip = await _repository.GetAsync(id);

            if (slip.EmployeeId != input.EmployeeId || slip.Year != input.Year || slip.Month != input.Month)
            {
                var duplicate = await _repository.FirstOrDefaultAsync(x =>
                    x.EmployeeId == input.EmployeeId &&
                    x.Year == input.Year &&
                    x.Month == input.Month &&
                    x.Id != id);

                if (duplicate != null)
                {
                    throw new UserFriendlyException("A payroll slip already exists for this employee in the selected month.");
                }
            }

            slip.EmployeeId = input.EmployeeId;
            slip.Year = input.Year;
            slip.Month = input.Month;
            slip.BasicSalary = input.BasicSalary;
            slip.TotalAllowances = input.TotalAllowances;
            slip.TotalDeductions = input.TotalDeductions;

            await _repository.UpdateAsync(slip, autoSave: true);

            return MapToDto(slip);
        }

        public async Task DeleteAsync(Guid id)
        {
            await _repository.DeleteAsync(id);
        }

        private static PayrollSlipDto MapToDto(PayrollSlip entity)
        {
            return new PayrollSlipDto
            {
                Id = entity.Id,
                EmployeeId = entity.EmployeeId,
                Year = entity.Year,
                Month = entity.Month,
                BasicSalary = entity.BasicSalary,
                TotalAllowances = entity.TotalAllowances,
                TotalDeductions = entity.TotalDeductions,
                NetSalary = entity.NetSalary,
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
