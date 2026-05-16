using System;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace HRSystem.Leaves
{
    public interface ILeaveRequestAppService : IApplicationService
    {
        Task<LeaveRequestDto> GetAsync(Guid id);

        Task<PagedResultDto<LeaveRequestDto>> GetListAsync(GetLeaveRequestListInput input);

        Task<LeaveRequestDto> CreateAsync(CreateLeaveRequestDto input);

        Task<LeaveRequestDto> ApproveAsync(Guid id, ApproveLeaveRequestDto input);

        Task<LeaveRequestDto> RejectAsync(Guid id, RejectLeaveRequestDto input);

        Task<LeaveRequestDto> CancelAsync(Guid id);

        Task DeleteAsync(Guid id);
    }
}
