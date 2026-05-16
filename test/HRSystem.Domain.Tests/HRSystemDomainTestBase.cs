using Volo.Abp.Modularity;

namespace HRSystem;

/* Inherit from this class for your domain layer tests. */
public abstract class HRSystemDomainTestBase<TStartupModule> : HRSystemTestBase<TStartupModule>
    where TStartupModule : IAbpModule
{

}
