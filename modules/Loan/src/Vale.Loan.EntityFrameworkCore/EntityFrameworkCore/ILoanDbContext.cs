using Volo.Abp.Data;
using Volo.Abp.EntityFrameworkCore;

namespace Vale.Loan.EntityFrameworkCore;

[ConnectionStringName(LoanDbProperties.ConnectionStringName)]
public interface ILoanDbContext : IEfCoreDbContext
{
    /* Add DbSet for each Aggregate Root here. Example:
     * DbSet<Question> Questions { get; }
     */
}
