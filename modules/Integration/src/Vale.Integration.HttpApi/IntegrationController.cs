using Vale.Integration.Localization;
using Volo.Abp.AspNetCore.Mvc;

namespace Vale.Integration;

public abstract class IntegrationController : AbpControllerBase
{
    protected IntegrationController()
    {
        LocalizationResource = typeof(IntegrationResource);
    }
}
