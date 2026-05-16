using System;
using System.Collections.Generic;
using System.Text;
using HRSystem.Localization;
using Volo.Abp.Application.Services;

namespace HRSystem;

/* Inherit your application services from this class.
 */
public abstract class HRSystemAppService : ApplicationService
{
    protected HRSystemAppService()
    {
        LocalizationResource = typeof(HRSystemResource);
    }
}
