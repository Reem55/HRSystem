using System;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace HRSystem.Positions
{
    public interface IPositionAppService : IApplicationService
    {
        Task<PositionDto> GetAsync(Guid id);

        Task<PagedResultDto<PositionDto>> GetListAsync(GetPositionListInput input);

        Task<PositionDto> CreateAsync(CreateUpdatePositionDto input);

        Task<PositionDto> UpdateAsync(Guid id, CreateUpdatePositionDto input);

        Task DeleteAsync(Guid id);
    }
}
