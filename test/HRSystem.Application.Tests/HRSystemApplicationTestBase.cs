using Volo.Abp.Modularity;

namespace HRSystem;

public abstract class HRSystemApplicationTestBase<TStartupModule> : HRSystemTestBase<TStartupModule>
    where TStartupModule : IAbpModule
{

}
