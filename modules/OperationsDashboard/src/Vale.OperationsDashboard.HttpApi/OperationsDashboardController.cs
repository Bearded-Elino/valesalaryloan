using Vale.OperationsDashboard.Localization;
using Volo.Abp.AspNetCore.Mvc;

namespace Vale.OperationsDashboard;

public abstract class OperationsDashboardController : AbpControllerBase
{
    protected OperationsDashboardController()
    {
        LocalizationResource = typeof(OperationsDashboardResource);
    }
}
