using Vale.Mandate.Localization;
using Volo.Abp.AspNetCore.Mvc;

namespace Vale.Mandate;

public abstract class MandateController : AbpControllerBase
{
    protected MandateController()
    {
        LocalizationResource = typeof(MandateResource);
    }
}
