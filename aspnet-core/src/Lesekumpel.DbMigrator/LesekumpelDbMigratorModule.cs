using Lesekumpel.EntityFrameworkCore;
using Volo.Abp.Autofac;
using Volo.Abp.Modularity;

namespace Lesekumpel.DbMigrator;

[DependsOn(
    typeof(AbpAutofacModule),
    typeof(LesekumpelEntityFrameworkCoreModule),
    typeof(LesekumpelApplicationContractsModule)
    )]
public class LesekumpelDbMigratorModule : AbpModule
{
}
