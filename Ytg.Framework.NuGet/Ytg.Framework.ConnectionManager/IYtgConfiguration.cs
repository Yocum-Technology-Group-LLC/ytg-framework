namespace Ytg.Framework.ConnectionManager;

public interface IYtgConfiguration
{
    public Dictionary<string, string> ConnectionStrings { get; set; }
    int DefaultQueryTimeoutInSeconds { get; set; }
    string DefaultConnectionStringName { get; set; }
}
