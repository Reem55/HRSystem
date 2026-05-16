using System;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Threading.Tasks;
using HRSystem.Employees;
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Domain.Repositories;

namespace HRSystem.Performance
{
    public class PerformanceReviewAppService : HRSystemAppService, IPerformanceReviewAppService
    {
        private readonly IRepository<PerformanceReview, Guid> _repository;
        private readonly IRepository<Employee, Guid> _employeeRepository;

        public PerformanceReviewAppService(
            IRepository<PerformanceReview, Guid> repository,
            IRepository<Employee, Guid> employeeRepository)
        {
            _repository = repository;
            _employeeRepository = employeeRepository;
        }

        public async Task<PerformanceReviewDto> GetAsync(Guid id)
        {
            var entity = await _repository.GetAsync(id);
            return ObjectMapper.Map<PerformanceReview, PerformanceReviewDto>(entity);
        }

        public async Task<PagedResultDto<PerformanceReviewDto>> GetListAsync(GetPerformanceReviewListInput input)
        {
            var queryable = await _repository.GetQueryableAsync();

            if (input.EmployeeId.HasValue)
            {
                queryable = queryable.Where(x => x.EmployeeId == input.EmployeeId.Value);
            }

            if (input.ReviewerId.HasValue)
            {
                queryable = queryable.Where(x => x.ReviewerId == input.ReviewerId.Value);
            }

            if (input.Year.HasValue)
            {
                queryable = queryable.Where(x => x.Year == input.Year.Value);
            }

            if (input.MinRating.HasValue)
            {
                queryable = queryable.Where(x => x.OverallRating >= input.MinRating.Value);
            }

            var totalCount = await AsyncExecuter.CountAsync(queryable);

            var sorting = string.IsNullOrWhiteSpace(input.Sorting) ? $"{nameof(PerformanceReview.Year)} desc" : input.Sorting;

            var items = await AsyncExecuter.ToListAsync(
                queryable.OrderBy(sorting).Skip(input.SkipCount).Take(input.MaxResultCount)
            );

            return new PagedResultDto<PerformanceReviewDto>(
                totalCount,
                items.Select(x => ObjectMapper.Map<PerformanceReview, PerformanceReviewDto>(x)).ToList()
            );
        }

        public async Task<PerformanceReviewDto> CreateAsync(CreateUpdatePerformanceReviewDto input)
        {
            var employee = await _employeeRepository.FindAsync(input.EmployeeId);
            if (employee == null)
            {
                throw new UserFriendlyException("Employee not found.");
            }

            var duplicate = await _repository.FirstOrDefaultAsync(x =>
                x.EmployeeId == input.EmployeeId && x.Year == input.Year);

            if (duplicate != null)
            {
                throw new UserFriendlyException("A review already exists for this employee in the selected year.");
            }

            var review = new PerformanceReview(
                GuidGenerator.Create(),
                CurrentTenant.Id,
                input.EmployeeId,
                input.ReviewerId,
                input.Year,
                input.OverallRating,
                input.Comments,
                input.Strengths,
                input.Weaknesses,
                input.ReviewDate
            );

            await _repository.InsertAsync(review, autoSave: true);

            return ObjectMapper.Map<PerformanceReview, PerformanceReviewDto>(review);
        }

        public async Task<PerformanceReviewDto> UpdateAsync(Guid id, CreateUpdatePerformanceReviewDto input)
        {
            var review = await _repository.GetAsync(id);

            if (review.EmployeeId != input.EmployeeId || review.Year != input.Year)
            {
                var duplicate = await _repository.FirstOrDefaultAsync(x =>
                    x.EmployeeId == input.EmployeeId && x.Year == input.Year && x.Id != id);

                if (duplicate != null)
                {
                    throw new UserFriendlyException("A review already exists for this employee in the selected year.");
                }
            }

            review.EmployeeId = input.EmployeeId;
            review.ReviewerId = input.ReviewerId;
            review.Year = input.Year;
            review.OverallRating = input.OverallRating;
            review.Comments = input.Comments;
            review.Strengths = input.Strengths;
            review.Weaknesses = input.Weaknesses;
            review.ReviewDate = input.ReviewDate;

            await _repository.UpdateAsync(review, autoSave: true);

            return ObjectMapper.Map<PerformanceReview, PerformanceReviewDto>(review);
        }

        public async Task DeleteAsync(Guid id)
        {
            await _repository.DeleteAsync(id);
        }
    }
}
