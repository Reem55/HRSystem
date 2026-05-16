using Volo.Abp.Modularity;

namespace HRSystem;

[DependsOn(
    typeof(HRSystemApplicationModule),
    typeof(HRSystemDomainTestModule)
)]
public class HRSystemApplicationTestModule : AbpModule
{

}
