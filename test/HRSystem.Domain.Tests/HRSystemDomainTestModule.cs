using Volo.Abp.Modularity;

namespace HRSystem;

[DependsOn(
    typeof(HRSystemDomainModule),
    typeof(HRSystemTestBaseModule)
)]
public class HRSystemDomainTestModule : AbpModule
{

}
