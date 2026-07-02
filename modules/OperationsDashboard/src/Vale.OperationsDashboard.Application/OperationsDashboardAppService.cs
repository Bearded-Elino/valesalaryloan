using Vale.OperationsDashboard.Localization;
using Volo.Abp.Application.Services;

namespace Vale.OperationsDashboard;

public abstract class OperationsDashboardAppService : ApplicationService
{
    protected OperationsDashboardAppService()
    {
        LocalizationResource = typeof(OperationsDashboardResource);
        ObjectMapperContext = typeof(OperationsDashboardApplicationModule);
    }
}
