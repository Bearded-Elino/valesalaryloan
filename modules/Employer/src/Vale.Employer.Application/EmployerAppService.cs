using Vale.Employer.Localization;
using Volo.Abp.Application.Services;

namespace Vale.Employer;

public abstract class EmployerAppService : ApplicationService
{
    protected EmployerAppService()
    {
        LocalizationResource = typeof(EmployerResource);
        ObjectMapperContext = typeof(EmployerApplicationModule);
    }
}
