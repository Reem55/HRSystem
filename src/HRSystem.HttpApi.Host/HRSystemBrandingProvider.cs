using Microsoft.Extensions.Localization;
using HRSystem.Localization;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Ui.Branding;

namespace HRSystem;

[Dependency(ReplaceServices = true)]
public class HRSystemBrandingProvider : DefaultBrandingProvider
{
    private IStringLocalizer<HRSystemResource> _localizer;

    public HRSystemBrandingProvider(IStringLocalizer<HRSystemResource> localizer)
    {
        _localizer = localizer;
    }

    public override string AppName => _localizer["AppName"];
}
