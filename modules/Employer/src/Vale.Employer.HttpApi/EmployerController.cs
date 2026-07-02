using Vale.Employer.Localization;
using Volo.Abp.AspNetCore.Mvc;

namespace Vale.Employer;

public abstract class EmployerController : AbpControllerBase
{
    protected EmployerController()
    {
        LocalizationResource = typeof(EmployerResource);
    }
}
