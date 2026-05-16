using HRSystem.Samples;
using Xunit;

namespace HRSystem.EntityFrameworkCore.Applications;

[Collection(HRSystemTestConsts.CollectionDefinitionName)]
public class EfCoreSampleAppServiceTests : SampleAppServiceTests<HRSystemEntityFrameworkCoreTestModule>
{

}
