using Volo.Abp.Data;
using Volo.Abp.EntityFrameworkCore;

namespace Vale.Integration.EntityFrameworkCore;

[ConnectionStringName(IntegrationDbProperties.ConnectionStringName)]
public interface IIntegrationDbContext : IEfCoreDbContext
{
    /* Add DbSet for each Aggregate Root here. Example:
     * DbSet<Question> Questions { get; }
     */
}
