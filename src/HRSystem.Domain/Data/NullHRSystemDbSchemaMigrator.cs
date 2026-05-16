using System.Threading.Tasks;
using Volo.Abp.DependencyInjection;

namespace HRSystem.Data;

/* This is used if database provider does't define
 * IHRSystemDbSchemaMigrator implementation.
 */
public class NullHRSystemDbSchemaMigrator : IHRSystemDbSchemaMigrator, ITransientDependency
{
    public Task MigrateAsync()
    {
        return Task.CompletedTask;
    }
}
