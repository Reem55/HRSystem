using HRSystem.Attendances;
using HRSystem.Departments;
using HRSystem.Employees;
using HRSystem.Leaves;
using HRSystem.Performance;
using HRSystem.Positions;
using Riok.Mapperly.Abstractions;
using Volo.Abp.Mapperly;

namespace HRSystem;

[Mapper]
public partial class DepartmentToDepartmentDtoMapper : MapperBase<Department, DepartmentDto>
{
    [MapperIgnoreSource(nameof(Department.TenantId))]
    [MapperIgnoreSource(nameof(Department.ExtraProperties))]
    [MapperIgnoreSource(nameof(Department.ConcurrencyStamp))]
    public override partial DepartmentDto Map(Department source);

    [MapperIgnoreSource(nameof(Department.TenantId))]
    [MapperIgnoreSource(nameof(Department.ExtraProperties))]
    [MapperIgnoreSource(nameof(Department.ConcurrencyStamp))]
    public override partial void Map(Department source, DepartmentDto destination);
}

[Mapper]
public partial class PositionToPositionDtoMapper : MapperBase<Position, PositionDto>
{
    [MapperIgnoreSource(nameof(Position.TenantId))]
    [MapperIgnoreSource(nameof(Position.ExtraProperties))]
    [MapperIgnoreSource(nameof(Position.ConcurrencyStamp))]
    public override partial PositionDto Map(Position source);

    [MapperIgnoreSource(nameof(Position.TenantId))]
    [MapperIgnoreSource(nameof(Position.ExtraProperties))]
    [MapperIgnoreSource(nameof(Position.ConcurrencyStamp))]
    public override partial void Map(Position source, PositionDto destination);
}

[Mapper]
public partial class EmployeeToEmployeeDtoMapper : MapperBase<Employee, EmployeeDto>
{
    [MapperIgnoreSource(nameof(Employee.TenantId))]
    [MapperIgnoreSource(nameof(Employee.ExtraProperties))]
    [MapperIgnoreSource(nameof(Employee.ConcurrencyStamp))]
    public override partial EmployeeDto Map(Employee source);

    [MapperIgnoreSource(nameof(Employee.TenantId))]
    [MapperIgnoreSource(nameof(Employee.ExtraProperties))]
    [MapperIgnoreSource(nameof(Employee.ConcurrencyStamp))]
    public override partial void Map(Employee source, EmployeeDto destination);
}

[Mapper]
public partial class LeaveRequestToLeaveRequestDtoMapper : MapperBase<LeaveRequest, LeaveRequestDto>
{
    [MapperIgnoreSource(nameof(LeaveRequest.TenantId))]
    [MapperIgnoreSource(nameof(LeaveRequest.ExtraProperties))]
    [MapperIgnoreSource(nameof(LeaveRequest.ConcurrencyStamp))]
    public override partial LeaveRequestDto Map(LeaveRequest source);

    [MapperIgnoreSource(nameof(LeaveRequest.TenantId))]
    [MapperIgnoreSource(nameof(LeaveRequest.ExtraProperties))]
    [MapperIgnoreSource(nameof(LeaveRequest.ConcurrencyStamp))]
    public override partial void Map(LeaveRequest source, LeaveRequestDto destination);
}

[Mapper]
public partial class AttendanceToAttendanceDtoMapper : MapperBase<Attendance, AttendanceDto>
{
    [MapperIgnoreSource(nameof(Attendance.TenantId))]
    [MapperIgnoreSource(nameof(Attendance.ExtraProperties))]
    [MapperIgnoreSource(nameof(Attendance.ConcurrencyStamp))]
    public override partial AttendanceDto Map(Attendance source);

    [MapperIgnoreSource(nameof(Attendance.TenantId))]
    [MapperIgnoreSource(nameof(Attendance.ExtraProperties))]
    [MapperIgnoreSource(nameof(Attendance.ConcurrencyStamp))]
    public override partial void Map(Attendance source, AttendanceDto destination);
}

[Mapper]
public partial class PerformanceReviewToPerformanceReviewDtoMapper : MapperBase<PerformanceReview, PerformanceReviewDto>
{
    [MapperIgnoreSource(nameof(PerformanceReview.TenantId))]
    [MapperIgnoreSource(nameof(PerformanceReview.ExtraProperties))]
    [MapperIgnoreSource(nameof(PerformanceReview.ConcurrencyStamp))]
    public override partial PerformanceReviewDto Map(PerformanceReview source);

    [MapperIgnoreSource(nameof(PerformanceReview.TenantId))]
    [MapperIgnoreSource(nameof(PerformanceReview.ExtraProperties))]
    [MapperIgnoreSource(nameof(PerformanceReview.ConcurrencyStamp))]
    public override partial void Map(PerformanceReview source, PerformanceReviewDto destination);
}
