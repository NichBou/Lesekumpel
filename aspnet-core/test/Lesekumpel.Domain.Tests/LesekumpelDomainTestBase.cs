using Volo.Abp.Modularity;

namespace Lesekumpel;

/* Inherit from this class for your domain layer tests. */
public abstract class LesekumpelDomainTestBase<TStartupModule> : LesekumpelTestBase<TStartupModule>
    where TStartupModule : IAbpModule
{

}
