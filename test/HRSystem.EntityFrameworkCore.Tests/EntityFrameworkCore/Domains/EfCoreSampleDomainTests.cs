using HRSystem.Samples;
using Xunit;

namespace HRSystem.EntityFrameworkCore.Domains;

[Collection(HRSystemTestConsts.CollectionDefinitionName)]
public class EfCoreSampleDomainTests : SampleDomainTests<HRSystemEntityFrameworkCoreTestModule>
{

}
