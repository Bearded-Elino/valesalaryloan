using Vale.SalaryLoan.Localization;
using Volo.Abp.AspNetCore.Mvc;

namespace Vale.SalaryLoan.Controllers;

/* Inherit your controllers from this class.
 */
public abstract class SalaryLoanController : AbpControllerBase
{
    protected SalaryLoanController()
    {
        LocalizationResource = typeof(SalaryLoanResource);
    }
}
