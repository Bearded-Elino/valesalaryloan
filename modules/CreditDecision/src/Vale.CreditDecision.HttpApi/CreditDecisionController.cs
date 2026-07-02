using Vale.CreditDecision.Localization;
using Volo.Abp.AspNetCore.Mvc;

namespace Vale.CreditDecision;

public abstract class CreditDecisionController : AbpControllerBase
{
    protected CreditDecisionController()
    {
        LocalizationResource = typeof(CreditDecisionResource);
    }
}
