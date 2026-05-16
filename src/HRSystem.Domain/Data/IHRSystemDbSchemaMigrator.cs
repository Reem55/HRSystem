using System.Threading.Tasks;

namespace HRSystem.Data;

public interface IHRSystemDbSchemaMigrator
{
    Task MigrateAsync();
}
