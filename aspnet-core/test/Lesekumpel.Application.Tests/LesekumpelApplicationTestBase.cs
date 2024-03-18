using Volo.Abp.Modularity;

namespace Lesekumpel;

public abstract class LesekumpelApplicationTestBase<TStartupModule> : LesekumpelTestBase<TStartupModule>
    where TStartupModule : IAbpModule
{

}
