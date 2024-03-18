using System;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Lesekumpel.Data;
using Volo.Abp.DependencyInjection;

namespace Lesekumpel.EntityFrameworkCore;

public class EntityFrameworkCoreLesekumpelDbSchemaMigrator
    : ILesekumpelDbSchemaMigrator, ITransientDependency
{
    private readonly IServiceProvider _serviceProvider;

    public EntityFrameworkCoreLesekumpelDbSchemaMigrator(
        IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public async Task MigrateAsync()
    {
        /* We intentionally resolve the LesekumpelDbContext
         * from IServiceProvider (instead of directly injecting it)
         * to properly get the connection string of the current tenant in the
         * current scope.
         */

        await _serviceProvider
            .GetRequiredService<LesekumpelDbContext>()
            .Database
            .MigrateAsync();
    }
}
