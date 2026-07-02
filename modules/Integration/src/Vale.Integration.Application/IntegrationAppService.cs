using Vale.Integration.Localization;
using Volo.Abp.Application.Services;

namespace Vale.Integration;

public abstract class IntegrationAppService : ApplicationService
{
    protected IntegrationAppService()
    {
        LocalizationResource = typeof(IntegrationResource);
        ObjectMapperContext = typeof(IntegrationApplicationModule);
    }
}
