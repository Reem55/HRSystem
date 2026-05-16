using HRSystem.Attendances;
using HRSystem.Departments;
using HRSystem.Employees;
using HRSystem.Leaves;
using HRSystem.Payroll;
using HRSystem.Performance;
using HRSystem.Positions;
using Microsoft.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore.Modeling;
using Volo.Abp.AuditLogging.EntityFrameworkCore;
using Volo.Abp.BackgroundJobs.EntityFrameworkCore;
using Volo.Abp.Data;
using Volo.Abp.DependencyInjection;
using Volo.Abp.EntityFrameworkCore;
using Volo.Abp.FeatureManagement.EntityFrameworkCore;
using Volo.Abp.Identity;
using Volo.Abp.Identity.EntityFrameworkCore;
using Volo.Abp.OpenIddict.EntityFrameworkCore;
using Volo.Abp.PermissionManagement.EntityFrameworkCore;
using Volo.Abp.SettingManagement.EntityFrameworkCore;
using Volo.Abp.TenantManagement;
using Volo.Abp.TenantManagement.EntityFrameworkCore;

namespace HRSystem.EntityFrameworkCore;

[ReplaceDbContext(typeof(IIdentityDbContext))]
[ReplaceDbContext(typeof(ITenantManagementDbContext))]
[ConnectionStringName("Default")]
public class HRSystemDbContext :
    AbpDbContext<HRSystemDbContext>,
    IIdentityDbContext,
    ITenantManagementDbContext
{
    /* Add DbSet properties for your Aggregate Roots / Entities here. */

    #region Entities from the modules

    /* Notice: We only implemented IIdentityDbContext and ITenantManagementDbContext
     * and replaced them for this DbContext. This allows you to perform JOIN
     * queries for the entities of these modules over the repositories easily. You
     * typically don't need that for other modules. But, if you need, you can
     * implement the DbContext interface of the needed module and use ReplaceDbContext
     * attribute just like IIdentityDbContext and ITenantManagementDbContext.
     *
     * More info: Replacing a DbContext of a module ensures that the related module
     * uses this DbContext on runtime. Otherwise, it will use its own DbContext class.
     */

    //Identity
    public DbSet<IdentityUser> Users { get; set; }
    public DbSet<IdentityRole> Roles { get; set; }
    public DbSet<IdentityClaimType> ClaimTypes { get; set; }
    public DbSet<OrganizationUnit> OrganizationUnits { get; set; }
    public DbSet<IdentitySecurityLog> SecurityLogs { get; set; }
    public DbSet<IdentityLinkUser> LinkUsers { get; set; }
    public DbSet<IdentityUserDelegation> UserDelegations { get; set; }
    public DbSet<IdentitySession> Sessions { get; set; }
    // Tenant Management
    public DbSet<Tenant> Tenants { get; set; }
    public DbSet<TenantConnectionString> TenantConnectionStrings { get; set; }

    #endregion

    public DbSet<Department> Departments { get; set; }
    public DbSet<Position> Positions { get; set; }
    public DbSet<Employee> Employees { get; set; }
    public DbSet<LeaveRequest> LeaveRequests { get; set; }
    public DbSet<EmployeeLeaveBalance> EmployeeLeaveBalances { get; set; }
    public DbSet<Attendance> Attendances { get; set; }
    public DbSet<PayrollSlip> PayrollSlips { get; set; }
    public DbSet<PerformanceReview> PerformanceReviews { get; set; }

    public HRSystemDbContext(DbContextOptions<HRSystemDbContext> options)
        : base(options)
    {

    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        /* Include modules to your migration db context */

        builder.ConfigurePermissionManagement();
        builder.ConfigureSettingManagement();
        builder.ConfigureBackgroundJobs();
        builder.ConfigureAuditLogging();
        builder.ConfigureIdentity();
        builder.ConfigureOpenIddict();
        builder.ConfigureFeatureManagement();
        builder.ConfigureTenantManagement();

        builder.Entity<Department>(b =>
        {
            b.ToTable(HRSystemConsts.DbTablePrefix + "Departments", HRSystemConsts.DbSchema);
            b.ConfigureByConvention();
            b.Property(x => x.Name).IsRequired().HasMaxLength(150);
            b.Property(x => x.Code).IsRequired().HasMaxLength(50);
            b.Property(x => x.Description).HasMaxLength(500);
            b.HasIndex(x => x.Code);
        });

        builder.Entity<Position>(b =>
        {
            b.ToTable(HRSystemConsts.DbTablePrefix + "Positions", HRSystemConsts.DbSchema);
            b.ConfigureByConvention();
            b.Property(x => x.Title).IsRequired().HasMaxLength(150);
            b.Property(x => x.Code).IsRequired().HasMaxLength(50);
            b.Property(x => x.Description).HasMaxLength(500);
            b.Property(x => x.MinSalary).HasColumnType("decimal(18,2)");
            b.Property(x => x.MaxSalary).HasColumnType("decimal(18,2)");
            b.HasIndex(x => x.Code);
            b.HasIndex(x => x.DepartmentId);
        });

        builder.Entity<Employee>(b =>
        {
            b.ToTable(HRSystemConsts.DbTablePrefix + "Employees", HRSystemConsts.DbSchema);
            b.ConfigureByConvention();
            b.Property(x => x.EmployeeCode).IsRequired().HasMaxLength(50);
            b.Property(x => x.FullName).IsRequired().HasMaxLength(200);
            b.Property(x => x.Email).HasMaxLength(150);
            b.Property(x => x.Phone).HasMaxLength(30);
            b.Property(x => x.Notes).HasMaxLength(1000);
            b.Property(x => x.BasicSalary).HasColumnType("decimal(18,2)");
            b.HasIndex(x => x.EmployeeCode);
            b.HasIndex(x => x.UserId);
            b.HasIndex(x => x.PositionId);
        });

        builder.Entity<LeaveRequest>(b =>
        {
            b.ToTable(HRSystemConsts.DbTablePrefix + "LeaveRequests", HRSystemConsts.DbSchema);
            b.ConfigureByConvention();
            b.Property(x => x.Reason).HasMaxLength(1000);
            b.Property(x => x.ApprovalNotes).HasMaxLength(1000);
            b.HasIndex(x => x.EmployeeId);
            b.HasIndex(x => x.Status);
        });

        builder.Entity<EmployeeLeaveBalance>(b =>
        {
            b.ToTable(HRSystemConsts.DbTablePrefix + "EmployeeLeaveBalances", HRSystemConsts.DbSchema);
            b.ConfigureByConvention();
            b.Ignore(x => x.RemainingDays);
            b.HasIndex(x => new { x.EmployeeId, x.LeaveType, x.Year }).IsUnique();
        });

        builder.Entity<Attendance>(b =>
        {
            b.ToTable(HRSystemConsts.DbTablePrefix + "Attendances", HRSystemConsts.DbSchema);
            b.ConfigureByConvention();
            b.Property(x => x.WorkedHours).HasColumnType("decimal(5,2)");
            b.HasIndex(x => new { x.EmployeeId, x.Date }).IsUnique();
        });

        builder.Entity<PayrollSlip>(b =>
        {
            b.ToTable(HRSystemConsts.DbTablePrefix + "PayrollSlips", HRSystemConsts.DbSchema);
            b.ConfigureByConvention();
            b.Property(x => x.BasicSalary).HasColumnType("decimal(18,2)");
            b.Property(x => x.TotalAllowances).HasColumnType("decimal(18,2)");
            b.Property(x => x.TotalDeductions).HasColumnType("decimal(18,2)");
            b.Ignore(x => x.NetSalary);
            b.HasIndex(x => new { x.EmployeeId, x.Year, x.Month }).IsUnique();
        });

        builder.Entity<PerformanceReview>(b =>
        {
            b.ToTable(HRSystemConsts.DbTablePrefix + "PerformanceReviews", HRSystemConsts.DbSchema);
            b.ConfigureByConvention();
            b.Property(x => x.Comments).HasMaxLength(2000);
            b.Property(x => x.Strengths).HasMaxLength(2000);
            b.Property(x => x.Weaknesses).HasMaxLength(2000);
            b.HasIndex(x => new { x.EmployeeId, x.Year }).IsUnique();
        });
    }
}
