using System.Threading.Tasks;
using Volo.Abp.DependencyInjection;

namespace Lesekumpel.Data;

/* This is used if database provider does't define
 * ILesekumpelDbSchemaMigrator implementation.
 */
public class NullLesekumpelDbSchemaMigrator : ILesekumpelDbSchemaMigrator, ITransientDependency
{
    public Task MigrateAsync()
    {
        return Task.CompletedTask;
    }
}
