using Volo.Abp.Data;
using Volo.Abp.EntityFrameworkCore;

namespace Vale.Mandate.EntityFrameworkCore;

[ConnectionStringName(MandateDbProperties.ConnectionStringName)]
public interface IMandateDbContext : IEfCoreDbContext
{
    /* Add DbSet for each Aggregate Root here. Example:
     * DbSet<Question> Questions { get; }
     */
}
