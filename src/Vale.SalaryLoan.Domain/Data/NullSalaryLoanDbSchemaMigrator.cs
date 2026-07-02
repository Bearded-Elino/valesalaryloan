using System.Threading.Tasks;
using Volo.Abp.DependencyInjection;

namespace Vale.SalaryLoan.Data;

/* This is used if database provider does't define
 * ISalaryLoanDbSchemaMigrator implementation.
 */
public class NullSalaryLoanDbSchemaMigrator : ISalaryLoanDbSchemaMigrator, ITransientDependency
{
    public Task MigrateAsync()
    {
        return Task.CompletedTask;
    }
}
