namespace Application.Core.Repositories
{
    public interface IDatabaseConfiguration
    {
        string GetConnectionString();
        string GetProviderName();
        string GetDatabaseName();
        bool IsConnectionStringValid();
        bool TestConnection();
    }
}
