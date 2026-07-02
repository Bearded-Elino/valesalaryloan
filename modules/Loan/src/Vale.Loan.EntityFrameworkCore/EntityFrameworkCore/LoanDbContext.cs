using Microsoft.EntityFrameworkCore;
using Volo.Abp.Data;
using Volo.Abp.EntityFrameworkCore;

namespace Vale.Loan.EntityFrameworkCore;

[ConnectionStringName(LoanDbProperties.ConnectionStringName)]
public class LoanDbContext : AbpDbContext<LoanDbContext>, ILoanDbContext
{
    /* Add DbSet for each Aggregate Root here. Example:
     * public DbSet<Question> Questions { get; set; }
     */

    public LoanDbContext(DbContextOptions<LoanDbContext> options)
        : base(options)
    {

    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.ConfigureLoan();
    }
}
