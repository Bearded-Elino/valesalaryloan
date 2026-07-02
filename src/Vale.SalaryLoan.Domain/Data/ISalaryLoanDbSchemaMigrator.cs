using System.Threading.Tasks;

namespace Vale.SalaryLoan.Data;

public interface ISalaryLoanDbSchemaMigrator
{
    Task MigrateAsync();
}
