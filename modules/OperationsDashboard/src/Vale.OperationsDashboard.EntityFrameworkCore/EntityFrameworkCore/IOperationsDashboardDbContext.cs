using Volo.Abp.Data;
using Volo.Abp.EntityFrameworkCore;

namespace Vale.OperationsDashboard.EntityFrameworkCore;

[ConnectionStringName(OperationsDashboardDbProperties.ConnectionStringName)]
public interface IOperationsDashboardDbContext : IEfCoreDbContext
{
    /* Add DbSet for each Aggregate Root here. Example:
     * DbSet<Question> Questions { get; }
     */
}
