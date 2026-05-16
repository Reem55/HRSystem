using System;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace HRSystem.Leaves
{
    public interface IEmployeeLeaveBalanceAppService : IApplicationService
    {
        Task<EmployeeLeaveBalanceDto> GetAsync(Guid id);

        Task<PagedResultDto<EmployeeLeaveBalanceDto>> GetListAsync(GetEmployeeLeaveBalanceListInput input);

        Task<EmployeeLeaveBalanceDto> CreateAsync(CreateUpdateEmployeeLeaveBalanceDto input);

        Task<EmployeeLeaveBalanceDto> UpdateAsync(Guid id, CreateUpdateEmployeeLeaveBalanceDto input);

        Task DeleteAsync(Guid id);
    }
}
