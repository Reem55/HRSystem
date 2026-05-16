using System;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace HRSystem.Payroll
{
    public interface IPayrollSlipAppService : IApplicationService
    {
        Task<PayrollSlipDto> GetAsync(Guid id);

        Task<PagedResultDto<PayrollSlipDto>> GetListAsync(GetPayrollSlipListInput input);

        Task<PayrollSlipDto> CreateAsync(CreateUpdatePayrollSlipDto input);

        Task<PayrollSlipDto> UpdateAsync(Guid id, CreateUpdatePayrollSlipDto input);

        Task DeleteAsync(Guid id);
    }
}
