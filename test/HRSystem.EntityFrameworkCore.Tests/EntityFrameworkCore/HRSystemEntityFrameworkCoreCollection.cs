using Xunit;

namespace HRSystem.EntityFrameworkCore;

[CollectionDefinition(HRSystemTestConsts.CollectionDefinitionName)]
public class HRSystemEntityFrameworkCoreCollection : ICollectionFixture<HRSystemEntityFrameworkCoreFixture>
{

}
