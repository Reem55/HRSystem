using HRSystem.EntityFrameworkCore;
using Volo.Abp.Autofac;
using Volo.Abp.Modularity;

namespace HRSystem.DbMigrator;

[DependsOn(
    typeof(AbpAutofacModule),
    typeof(HRSystemEntityFrameworkCoreModule),
    typeof(HRSystemApplicationContractsModule)
    )]
public class HRSystemDbMigratorModule : AbpModule
{
}
