namespace Ytg.Framework.ConnectionManager;

public abstract class DatabaseSettings : IYtgConfiguration
{
    protected const int DefaultSqlQueryTimeoutInSeconds = 30;

    protected DatabaseSettings() 
    {

    }
    public int DefaultQueryTimeoutInSeconds { get; set; }
    public Dictionary<string, string> ConnectionStrings { get; set; }
    public string DefaultConnectionStringName { get;set; }
}
