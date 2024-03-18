using Lesekumpel.Samples;
using Xunit;

namespace Lesekumpel.EntityFrameworkCore.Domains;

[Collection(LesekumpelTestConsts.CollectionDefinitionName)]
public class EfCoreSampleDomainTests : SampleDomainTests<LesekumpelEntityFrameworkCoreTestModule>
{

}
