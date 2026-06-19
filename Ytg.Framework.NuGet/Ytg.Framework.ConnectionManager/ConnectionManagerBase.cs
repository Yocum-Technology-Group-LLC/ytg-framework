namespace Ytg.Framework.ConnectionManager;

public abstract class ConnectionManagerBase : IYtgConnectionManager
{
    private readonly IYtgConfiguration _dbConfiguration;

    public ConnectionManagerBase(IYtgConfiguration dbConfiguration)
    {
        _dbConfiguration = dbConfiguration;
    }
    public string DefaultConnectionStringName
    { 
        get
        {
            if(string.IsNullOrWhiteSpace(_dbConfiguration.DefaultConnectionStringName))
            {
                throw new ArgumentNullException("The DefaultConnectionStringName configuration value is not set!");
            }

            return _dbConfiguration.DefaultConnectionStringName;
        } 
    }
    public int DefaultQueryTimeoutInSeconds
    {
        get
        {
            return _dbConfiguration.DefaultQueryTimeoutInSeconds;
        }
    }
    protected string DefaultConnectionString
    {
        get
        {
            if(_dbConfiguration.ConnectionStrings is null)
            {
                throw new ArgumentNullException("No connection strings have been configured!");
            }

            return _dbConfiguration.ConnectionStrings[DefaultConnectionStringName].ToString(); 
        }
    }
    protected string GetConnectionString(string connectionStringName)
    {
        if(string.IsNullOrEmpty(connectionStringName))
        {
            return DefaultConnectionString;
        }
        else
        {
            if(_dbConfiguration.ConnectionStrings.TryGetValue(connectionStringName, out var connectionString))
            {
                return connectionString;
            }
            else
            {
                throw new ArgumentOutOfRangeException($"Connection string named {connectionStringName} not found in the list of configured connection strings.");
            }
        }
    }
    public abstract IYtgConnection CreateConnection(string connectionStringName = "");

    public abstract IYtgConnection CreateOpenConnection(string connectionStringName = "");

    public abstract Task<IYtgConnection> CreateOpenConnectionAsync(string connectionStringName = "");
}
