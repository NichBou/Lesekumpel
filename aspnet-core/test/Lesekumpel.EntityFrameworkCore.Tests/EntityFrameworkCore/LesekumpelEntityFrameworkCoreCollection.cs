using Xunit;

namespace Lesekumpel.EntityFrameworkCore;

[CollectionDefinition(LesekumpelTestConsts.CollectionDefinitionName)]
public class LesekumpelEntityFrameworkCoreCollection : ICollectionFixture<LesekumpelEntityFrameworkCoreFixture>
{

}
