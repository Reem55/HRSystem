using HRSystem.Localization;
using Volo.Abp.AspNetCore.Mvc;

namespace HRSystem.Controllers;

/* Inherit your controllers from this class.
 */
public abstract class HRSystemController : AbpControllerBase
{
    protected HRSystemController()
    {
        LocalizationResource = typeof(HRSystemResource);
    }
}
