using System;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace HRSystem.Performance
{
    public interface IPerformanceReviewAppService : IApplicationService
    {
        Task<PerformanceReviewDto> GetAsync(Guid id);

        Task<PagedResultDto<PerformanceReviewDto>> GetListAsync(GetPerformanceReviewListInput input);

        Task<PerformanceReviewDto> CreateAsync(CreateUpdatePerformanceReviewDto input);

        Task<PerformanceReviewDto> UpdateAsync(Guid id, CreateUpdatePerformanceReviewDto input);

        Task DeleteAsync(Guid id);
    }
}
