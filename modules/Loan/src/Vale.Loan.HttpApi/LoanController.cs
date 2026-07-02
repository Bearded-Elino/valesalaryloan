using Vale.Loan.Localization;
using Volo.Abp.AspNetCore.Mvc;

namespace Vale.Loan;

public abstract class LoanController : AbpControllerBase
{
    protected LoanController()
    {
        LocalizationResource = typeof(LoanResource);
    }
}
