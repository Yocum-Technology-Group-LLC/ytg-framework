using System.Data;

namespace Ytg.Framework.ConnectionManager;

public interface IYtgReader : IDataReader
{
    Task<bool> ReadAsync();
    Task NextResultAsync();
    bool IsNull(string name);
    bool GetBoolean(string name);
    byte GetByte(string name);
    long GetBytes(string name, long fieldOffset, byte[] buffer, int bufferOffset, int length);
    DateTime GetDateTime(string name);
    decimal GetDecimal(string name);
    Int16 GetInt16(string name);
    Int32 GetInt32(string name);
    Int64 GetInt64(string name);
    string GetString(string name);
    DateTime? GetNullableDateTime(string name);
    decimal? GetNullableDecimal(string name);
    int? GetNullableInt32(string name);
    long? GetNullableInt64(string name);
}
