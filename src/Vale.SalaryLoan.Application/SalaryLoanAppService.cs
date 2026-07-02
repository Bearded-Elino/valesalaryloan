using System;
using System.Collections.Generic;
using System.Text;
using Vale.SalaryLoan.Localization;
using Volo.Abp.Application.Services;

namespace Vale.SalaryLoan;

/* Inherit your application services from this class.
 */
public abstract class SalaryLoanAppService : ApplicationService
{
    protected SalaryLoanAppService()
    {
        LocalizationResource = typeof(SalaryLoanResource);
    }
}
