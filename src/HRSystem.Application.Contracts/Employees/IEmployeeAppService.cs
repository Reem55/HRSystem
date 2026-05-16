using System;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace HRSystem.Employees
{
    public interface IEmployeeAppService : IApplicationService
    {
        Task<EmployeeDto> GetAsync(Guid id);

        Task<PagedResultDto<EmployeeDto>> GetListAsync(GetEmployeeListInput input);

        Task<EmployeeDto> CreateAsync(CreateUpdateEmployeeDto input);

        Task<EmployeeDto> UpdateAsync(Guid id, CreateUpdateEmployeeDto input);

        Task DeleteAsync(Guid id);
    }
}
