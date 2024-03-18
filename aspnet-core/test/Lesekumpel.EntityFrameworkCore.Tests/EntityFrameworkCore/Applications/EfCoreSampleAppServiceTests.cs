using Lesekumpel.Samples;
using Xunit;

namespace Lesekumpel.EntityFrameworkCore.Applications;

[Collection(LesekumpelTestConsts.CollectionDefinitionName)]
public class EfCoreSampleAppServiceTests : SampleAppServiceTests<LesekumpelEntityFrameworkCoreTestModule>
{

}
