using System.Threading.Tasks;

namespace Lesekumpel.Data;

public interface ILesekumpelDbSchemaMigrator
{
    Task MigrateAsync();
}
