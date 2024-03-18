using Volo.Abp.DependencyInjection;
using Volo.Abp.Ui.Branding;

namespace Lesekumpel;

[Dependency(ReplaceServices = true)]
public class LesekumpelBrandingProvider : DefaultBrandingProvider
{
    public override string AppName => "Lesekumpel";
}
