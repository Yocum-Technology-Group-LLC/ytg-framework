namespace Ytg.Framework.ConnectionManager;

public class MaximumQueryRetriesException : Exception
{
    public MaximumQueryRetriesException(string? message) : base(message)
    {
    }
}
