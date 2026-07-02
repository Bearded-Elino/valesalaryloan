using Volo.Abp.Data;
using Volo.Abp.EntityFrameworkCore;

namespace Vale.Employer.EntityFrameworkCore;

[ConnectionStringName(EmployerDbProperties.ConnectionStringName)]
public interface IEmployerDbContext : IEfCoreDbContext
{
    /* Add DbSet for each Aggregate Root here. Example:
     * DbSet<Question> Questions { get; }
     */
}
