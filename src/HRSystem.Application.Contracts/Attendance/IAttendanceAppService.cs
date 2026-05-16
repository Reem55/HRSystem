using System;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace HRSystem.Attendances
{
    public interface IAttendanceAppService : IApplicationService
    {
        Task<AttendanceDto> GetAsync(Guid id);

        Task<PagedResultDto<AttendanceDto>> GetListAsync(GetAttendanceListInput input);

        Task<AttendanceDto> CheckInAsync(CheckInDto input);

        Task<AttendanceDto> CheckOutAsync(CheckOutDto input);

        Task DeleteAsync(Guid id);
    }
}
