using System;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Vale.SalaryLoan.Data;
using Volo.Abp.DependencyInjection;

namespace Vale.SalaryLoan.EntityFrameworkCore;

public class EntityFrameworkCoreSalaryLoanDbSchemaMigrator
    : ISalaryLoanDbSchemaMigrator, ITransientDependency
{
    private readonly IServiceProvider _serviceProvider;

    public EntityFrameworkCoreSalaryLoanDbSchemaMigrator(
        IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public async Task MigrateAsync()
    {
        /* We intentionally resolve the SalaryLoanDbContext
         * from IServiceProvider (instead of directly injecting it)
         * to properly get the connection string of the current tenant in the
         * current scope.
         */

        await _serviceProvider
            .GetRequiredService<SalaryLoanDbContext>()
            .Database
            .MigrateAsync();
    }
}
