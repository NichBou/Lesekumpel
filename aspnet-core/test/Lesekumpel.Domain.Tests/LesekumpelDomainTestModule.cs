using Volo.Abp.Modularity;

namespace Lesekumpel;

[DependsOn(
    typeof(LesekumpelDomainModule),
    typeof(LesekumpelTestBaseModule)
)]
public class LesekumpelDomainTestModule : AbpModule
{

}
