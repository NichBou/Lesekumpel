using Lesekumpel.Localization;
using Volo.Abp.AspNetCore.Mvc;

namespace Lesekumpel.Controllers;

/* Inherit your controllers from this class.
 */
public abstract class LesekumpelController : AbpControllerBase
{
    protected LesekumpelController()
    {
        LocalizationResource = typeof(LesekumpelResource);
    }
}
