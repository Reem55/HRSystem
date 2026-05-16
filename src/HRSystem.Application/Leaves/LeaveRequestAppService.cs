using System;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Threading.Tasks;
using HRSystem.Employees;
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Domain.Repositories;

namespace HRSystem.Leaves
{
    public class LeaveRequestAppService : HRSystemAppService, ILeaveRequestAppService
    {
        private readonly IRepository<LeaveRequest, Guid> _repository;
        private readonly IRepository<Employee, Guid> _employeeRepository;
        private readonly IRepository<EmployeeLeaveBalance, Guid> _balanceRepository;

        public LeaveRequestAppService(
            IRepository<LeaveRequest, Guid> repository,
            IRepository<Employee, Guid> employeeRepository,
            IRepository<EmployeeLeaveBalance, Guid> balanceRepository)
        {
            _repository = repository;
            _employeeRepository = employeeRepository;
            _balanceRepository = balanceRepository;
        }

        public async Task<LeaveRequestDto> GetAsync(Guid id)
        {
            var entity = await _repository.GetAsync(id);
            return ObjectMapper.Map<LeaveRequest, LeaveRequestDto>(entity);
        }

        public async Task<PagedResultDto<LeaveRequestDto>> GetListAsync(GetLeaveRequestListInput input)
        {
            var queryable = await _repository.GetQueryableAsync();

            if (input.EmployeeId.HasValue)
            {
                queryable = queryable.Where(x => x.EmployeeId == input.EmployeeId.Value);
            }

            if (input.LeaveType.HasValue)
            {
                queryable = queryable.Where(x => x.LeaveType == input.LeaveType.Value);
            }

            if (input.Status.HasValue)
            {
                queryable = queryable.Where(x => x.Status == input.Status.Value);
            }

            if (input.FromDate.HasValue)
            {
                queryable = queryable.Where(x => x.StartDate >= input.FromDate.Value);
            }

            if (input.ToDate.HasValue)
            {
                queryable = queryable.Where(x => x.EndDate <= input.ToDate.Value);
            }

            var totalCount = await AsyncExecuter.CountAsync(queryable);

            var sorting = string.IsNullOrWhiteSpace(input.Sorting) ? $"{nameof(LeaveRequest.StartDate)} desc" : input.Sorting;

            var items = await AsyncExecuter.ToListAsync(
                queryable.OrderBy(sorting).Skip(input.SkipCount).Take(input.MaxResultCount)
            );

            return new PagedResultDto<LeaveRequestDto>(
                totalCount,
                items.Select(x => ObjectMapper.Map<LeaveRequest, LeaveRequestDto>(x)).ToList()
            );
        }

        public async Task<LeaveRequestDto> CreateAsync(CreateLeaveRequestDto input)
        {
            var employee = await _employeeRepository.FindAsync(input.EmployeeId);
            if (employee == null)
            {
                throw new UserFriendlyException("Employee not found.");
            }

            if (input.EndDate < input.StartDate)
            {
                throw new UserFriendlyException("End date cannot be before start date.");
            }

            var totalDays = WorkingDaysCalculator.Calculate(input.StartDate, input.EndDate);
            if (totalDays <= 0)
            {
                throw new UserFriendlyException("Leave period must include at least one working day.");
            }

            await CheckOverlap(input.EmployeeId, input.StartDate, input.EndDate, null);

            if (input.LeaveType != LeaveType.Unpaid)
            {
                var year = input.StartDate.Year;
                var balance = await _balanceRepository.FirstOrDefaultAsync(x =>
                    x.EmployeeId == input.EmployeeId && x.LeaveType == input.LeaveType && x.Year == year);

                if (balance == null)
                {
                    throw new UserFriendlyException("No leave balance found for this leave type and year.");
                }

                if (balance.RemainingDays < totalDays)
                {
                    throw new UserFriendlyException($"Insufficient balance. Remaining: {balance.RemainingDays} days, Requested: {totalDays} days.");
                }
            }

            var request = new LeaveRequest(
                GuidGenerator.Create(),
                CurrentTenant.Id,
                input.EmployeeId,
                input.LeaveType,
                input.StartDate,
                input.EndDate,
                totalDays,
                input.Reason
            );

            await _repository.InsertAsync(request, autoSave: true);

            return ObjectMapper.Map<LeaveRequest, LeaveRequestDto>(request);
        }

        public async Task<LeaveRequestDto> ApproveAsync(Guid id, ApproveLeaveRequestDto input)
        {
            var request = await _repository.GetAsync(id);

            if (request.Status != LeaveStatus.Pending)
            {
                throw new UserFriendlyException("Only pending requests can be approved.");
            }

            if (request.LeaveType != LeaveType.Unpaid)
            {
                var balance = await _balanceRepository.FirstOrDefaultAsync(x =>
                    x.EmployeeId == request.EmployeeId &&
                    x.LeaveType == request.LeaveType &&
                    x.Year == request.StartDate.Year);

                if (balance == null)
                {
                    throw new UserFriendlyException("No leave balance found.");
                }

                if (balance.RemainingDays < request.TotalDays)
                {
                    throw new UserFriendlyException("Insufficient balance to approve this request.");
                }

                balance.UsedDays += request.TotalDays;
                await _balanceRepository.UpdateAsync(balance);
            }

            request.Status = LeaveStatus.Approved;
            request.ApprovedByUserId = CurrentUser.Id;
            request.ApprovalDate = DateTime.Now;
            request.ApprovalNotes = input.ApprovalNotes;

            await _repository.UpdateAsync(request, autoSave: true);

            return ObjectMapper.Map<LeaveRequest, LeaveRequestDto>(request);
        }

        public async Task<LeaveRequestDto> RejectAsync(Guid id, RejectLeaveRequestDto input)
        {
            var request = await _repository.GetAsync(id);

            if (request.Status != LeaveStatus.Pending)
            {
                throw new UserFriendlyException("Only pending requests can be rejected.");
            }

            request.Status = LeaveStatus.Rejected;
            request.ApprovedByUserId = CurrentUser.Id;
            request.ApprovalDate = DateTime.Now;
            request.ApprovalNotes = input.ApprovalNotes;

            await _repository.UpdateAsync(request, autoSave: true);

            return ObjectMapper.Map<LeaveRequest, LeaveRequestDto>(request);
        }

        public async Task<LeaveRequestDto> CancelAsync(Guid id)
        {
            var request = await _repository.GetAsync(id);

            if (request.Status == LeaveStatus.Cancelled)
            {
                throw new UserFriendlyException("Request is already cancelled.");
            }

            if (request.Status == LeaveStatus.Approved && request.LeaveType != LeaveType.Unpaid)
            {
                var balance = await _balanceRepository.FirstOrDefaultAsync(x =>
                    x.EmployeeId == request.EmployeeId &&
                    x.LeaveType == request.LeaveType &&
                    x.Year == request.StartDate.Year);

                if (balance != null)
                {
                    balance.UsedDays = Math.Max(0, balance.UsedDays - request.TotalDays);
                    await _balanceRepository.UpdateAsync(balance);
                }
            }

            request.Status = LeaveStatus.Cancelled;

            await _repository.UpdateAsync(request, autoSave: true);

            return ObjectMapper.Map<LeaveRequest, LeaveRequestDto>(request);
        }

        public async Task DeleteAsync(Guid id)
        {
            await _repository.DeleteAsync(id);
        }

        private async Task CheckOverlap(Guid employeeId, DateTime startDate, DateTime endDate, Guid? currentId)
        {
            var overlap = await _repository.FirstOrDefaultAsync(x =>
                x.EmployeeId == employeeId &&
                x.Status != LeaveStatus.Rejected &&
                x.Status != LeaveStatus.Cancelled &&
                (currentId == null || x.Id != currentId.Value) &&
                x.StartDate <= endDate &&
                x.EndDate >= startDate);

            if (overlap != null)
            {
                throw new UserFriendlyException("This period overlaps with an existing leave request.");
            }
        }
    }
}
