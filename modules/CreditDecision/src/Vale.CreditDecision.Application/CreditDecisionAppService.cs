using Vale.CreditDecision.Localization;
using Volo.Abp.Application.Services;

namespace Vale.CreditDecision;

public abstract class CreditDecisionAppService : ApplicationService
{
    protected CreditDecisionAppService()
    {
        LocalizationResource = typeof(CreditDecisionResource);
        ObjectMapperContext = typeof(CreditDecisionApplicationModule);
    }
}
