using System;
using System.Collections.Generic;
using System.Text;
using Lesekumpel.Localization;
using Volo.Abp.Application.Services;

namespace Lesekumpel;

/* Inherit your application services from this class.
 */
public abstract class LesekumpelAppService : ApplicationService
{
    protected LesekumpelAppService()
    {
        LocalizationResource = typeof(LesekumpelResource);
    }
}
