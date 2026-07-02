using Vale.SalaryLoan.Samples;
using Xunit;

namespace Vale.SalaryLoan.EntityFrameworkCore.Domains;

[Collection(SalaryLoanTestConsts.CollectionDefinitionName)]
public class EfCoreSampleDomainTests : SampleDomainTests<SalaryLoanEntityFrameworkCoreTestModule>
{

}
