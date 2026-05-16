using System;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Threading.Tasks;
using HRSystem.Employees;
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Domain.Repositories;

namespace HRSystem.Attendances
{
    public class AttendanceAppService : HRSystemAppService, IAttendanceAppService
    {
        private readonly IRepository<Attendance, Guid> _repository;
        private readonly IRepository<Employee, Guid> _employeeRepository;

        public AttendanceAppService(
            IRepository<Attendance, Guid> repository,
            IRepository<Employee, Guid> employeeRepository)
        {
            _repository = repository;
            _employeeRepository = employeeRepository;
        }

        public async Task<AttendanceDto> GetAsync(Guid id)
        {
            var entity = await _repository.GetAsync(id);
            return ObjectMapper.Map<Attendance, AttendanceDto>(entity);
        }

        public async Task<PagedResultDto<AttendanceDto>> GetListAsync(GetAttendanceListInput input)
        {
            var queryable = await _repository.GetQueryableAsync();

            if (input.EmployeeId.HasValue)
            {
                queryable = queryable.Where(x => x.EmployeeId == input.EmployeeId.Value);
            }

            if (input.FromDate.HasValue)
            {
                var from = input.FromDate.Value.Date;
                queryable = queryable.Where(x => x.Date >= from);
            }

            if (input.ToDate.HasValue)
            {
                var to = input.ToDate.Value.Date;
                queryable = queryable.Where(x => x.Date <= to);
            }

            var totalCount = await AsyncExecuter.CountAsync(queryable);

            var sorting = string.IsNullOrWhiteSpace(input.Sorting) ? $"{nameof(Attendance.Date)} desc" : input.Sorting;

            var items = await AsyncExecuter.ToListAsync(
                queryable.OrderBy(sorting).Skip(input.SkipCount).Take(input.MaxResultCount)
            );

            return new PagedResultDto<AttendanceDto>(
                totalCount,
                items.Select(x => ObjectMapper.Map<Attendance, AttendanceDto>(x)).ToList()
            );
        }

        public async Task<AttendanceDto> CheckInAsync(CheckInDto input)
        {
            var employee = await _employeeRepository.FindAsync(input.EmployeeId);
            if (employee == null)
            {
                throw new UserFriendlyException("Employee not found.");
            }

            var now = DateTime.Now;
            var today = now.Date;

            var existing = await _repository.FirstOrDefaultAsync(x =>
                x.EmployeeId == input.EmployeeId && x.Date == today);

            if (existing != null)
            {
                throw new UserFriendlyException("Already checked in today.");
            }

            var attendance = new Attendance(GuidGenerator.Create(), CurrentTenant.Id, input.EmployeeId, today)
            {
                CheckInTime = now
            };

            await _repository.InsertAsync(attendance, autoSave: true);

            return ObjectMapper.Map<Attendance, AttendanceDto>(attendance);
        }

        public async Task<AttendanceDto> CheckOutAsync(CheckOutDto input)
        {
            var now = DateTime.Now;
            var today = now.Date;

            var attendance = await _repository.FirstOrDefaultAsync(x =>
                x.EmployeeId == input.EmployeeId && x.Date == today);

            if (attendance == null)
            {
                throw new UserFriendlyException("No check-in found for today.");
            }

            if (attendance.CheckOutTime.HasValue)
            {
                throw new UserFriendlyException("Already checked out today.");
            }

            if (!attendance.CheckInTime.HasValue)
            {
                throw new UserFriendlyException("Check-in time is missing.");
            }

            attendance.CheckOutTime = now;
            var totalHours = (decimal)(now - attendance.CheckInTime.Value).TotalHours;
            attendance.WorkedHours = Math.Round(totalHours, 2);

            await _repository.UpdateAsync(attendance, autoSave: true);

            return ObjectMapper.Map<Attendance, AttendanceDto>(attendance);
        }

        public async Task DeleteAsync(Guid id)
        {
            await _repository.DeleteAsync(id);
        }
    }
}
