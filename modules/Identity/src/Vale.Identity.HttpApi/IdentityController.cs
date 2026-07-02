using Vale.Identity.Localization;
using Volo.Abp.AspNetCore.Mvc;

namespace Vale.Identity;

public abstract class IdentityController : AbpControllerBase
{
    protected IdentityController()
    {
        LocalizationResource = typeof(IdentityResource);
    }
}
