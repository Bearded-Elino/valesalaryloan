using Xunit;

namespace Vale.SalaryLoan.EntityFrameworkCore;

[CollectionDefinition(SalaryLoanTestConsts.CollectionDefinitionName)]
public class SalaryLoanEntityFrameworkCoreCollection : ICollectionFixture<SalaryLoanEntityFrameworkCoreFixture>
{

}
