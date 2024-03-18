using Volo.Abp.Modularity;

namespace Lesekumpel;

[DependsOn(
    typeof(LesekumpelApplicationModule),
    typeof(LesekumpelDomainTestModule)
)]
public class LesekumpelApplicationTestModule : AbpModule
{

}
