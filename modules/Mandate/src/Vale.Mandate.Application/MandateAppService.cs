using Vale.Mandate.Localization;
using Volo.Abp.Application.Services;

namespace Vale.Mandate;

public abstract class MandateAppService : ApplicationService
{
    protected MandateAppService()
    {
        LocalizationResource = typeof(MandateResource);
        ObjectMapperContext = typeof(MandateApplicationModule);
    }
}
