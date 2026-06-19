using System.Data;

namespace Ytg.Framework.ConnectionManager;

public interface IYtgParameterCollection : IDataParameterCollection
{
    void AddWithValue(string parameterName, object value);
    void AddWithValue(string parameterName, object value, ParameterDirection direction);
}
