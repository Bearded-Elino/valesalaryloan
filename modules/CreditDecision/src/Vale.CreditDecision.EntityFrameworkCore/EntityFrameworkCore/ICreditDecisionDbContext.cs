using Volo.Abp.Data;
using Volo.Abp.EntityFrameworkCore;

namespace Vale.CreditDecision.EntityFrameworkCore;

[ConnectionStringName(CreditDecisionDbProperties.ConnectionStringName)]
public interface ICreditDecisionDbContext : IEfCoreDbContext
{
    /* Add DbSet for each Aggregate Root here. Example:
     * DbSet<Question> Questions { get; }
     */
}
