using Vale.SalaryLoan.Samples;
using Xunit;

namespace Vale.SalaryLoan.EntityFrameworkCore.Applications;

[Collection(SalaryLoanTestConsts.CollectionDefinitionName)]
public class EfCoreSampleAppServiceTests : SampleAppServiceTests<SalaryLoanEntityFrameworkCoreTestModule>
{

}
