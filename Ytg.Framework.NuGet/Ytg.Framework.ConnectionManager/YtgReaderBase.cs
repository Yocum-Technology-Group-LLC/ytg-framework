using System.Data;
using System.Diagnostics.CodeAnalysis;

namespace Ytg.Framework.ConnectionManager;

public abstract class YtgReaderBase : IYtgReader, IDisposable
{
    protected IDataReader _reader;

    public YtgReaderBase()
    {

    }

    public object this[int i]
    {
        get
        {
            return _reader[i];
        }
    }

    public object this[string name]
    {
        get
        {
            return _reader[name];
        }
    }

    public int Depth
    {
        get
        {
            return _reader.Depth;
        }
    }

    public bool IsClosed
    {
        get
        {
            return _reader.IsClosed;
        }
    }

    public int RecordsAffected
    {
        get
        {
            return _reader.RecordsAffected;
        }
    }

    public int FieldCount
    {
        get
        {
            return _reader.FieldCount;
        }
    }

    public void Close()
    {
        _reader.Close();
    }

    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    public bool GetBoolean(string name)
    {
        return _reader.GetBoolean(_reader.GetOrdinal(name));
    }

    public bool GetBoolean(int i)
    {
        return _reader.GetBoolean(i);
    }

    public byte GetByte(string name)
    {
        return _reader.GetByte(_reader.GetOrdinal(name));
    }

    public byte GetByte(int i)
    {
        return _reader.GetByte(i);
    }

    public long GetBytes(string name, long fieldOffset, byte[] buffer, int bufferOffset, int length)
    {
        return _reader.GetBytes(_reader.GetOrdinal(name), fieldOffset, buffer, bufferOffset, length);
    }
    public long GetBytes(int i, long fieldOffset, byte[]? buffer, int bufferOffset, int length)
    {
        return _reader.GetBytes(i, fieldOffset, buffer, bufferOffset, length);
    }

    public char GetChar(int i)
    {
        return _reader.GetChar(i);
    }

    public long GetChars(int i, long fieldoffset, char[]? buffer, int bufferoffset, int length)
    {
        return _reader.GetChars(i, fieldoffset, buffer, bufferoffset, length);
    }

    public IDataReader GetData(int i)
    {
        return _reader.GetData(i);
    }

    public string GetDataTypeName(int i)
    {
        return _reader.GetDataTypeName(i);
    }

    public DateTime GetDateTime(string name)
    {
        return _reader.GetDateTime(_reader.GetOrdinal(name));
    }

    public DateTime GetDateTime(int i)
    {
        return _reader.GetDateTime(i);
    }

    public decimal GetDecimal(string name)
    {
        return _reader.GetDecimal(_reader.GetOrdinal(name));
    }

    public decimal GetDecimal(int i)
    {
        return _reader.GetDecimal(i);
    }

    public double GetDouble(int i)
    {
        return _reader.GetDouble(i);
    }

    [return: DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicFields | DynamicallyAccessedMemberTypes.PublicProperties)]
    public Type GetFieldType(int i)
    {
        return _reader.GetFieldType(i);
    }

    public float GetFloat(int i)
    {
        return _reader.GetFloat(i);
    }

    public Guid GetGuid(int i)
    {
        return _reader.GetGuid(i);
    }

    public short GetInt16(string name)
    {
        return _reader.GetInt16(_reader.GetOrdinal(name));
    }

    public short GetInt16(int i)
    {
        return _reader.GetInt16(i);
    }

    public int GetInt32(string name)
    {
        return _reader.GetInt32(_reader.GetOrdinal(name));
    }

    public int GetInt32(int i)
    {
        return _reader.GetInt32(i);
    }

    public long GetInt64(string name)
    {
        return _reader.GetInt64(_reader.GetOrdinal(name));
    }

    public long GetInt64(int i)
    {
        return _reader.GetInt64(i);
    }

    public string GetName(int i)
    {
        return _reader.GetName(i);
    }

    public string GetNullableString(string name)
    {
        return !_reader.IsDBNull(_reader.GetOrdinal(name))
            ? _reader.GetString(_reader.GetOrdinal(name)) : null;
    }

    public DateTime? GetNullableDateTime(string name)
    {
        return !_reader.IsDBNull(_reader.GetOrdinal(name))
            ? _reader.GetDateTime(_reader.GetOrdinal(name))
            : null;
    }

    public decimal? GetNullableDecimal(string name)
    {
        return !_reader.IsDBNull(_reader.GetOrdinal(name))
            ? _reader.GetDecimal(_reader.GetOrdinal(name))
            : null;
    }

    public int? GetNullableInt32(string name)
    {
        return !_reader.IsDBNull(_reader.GetOrdinal(name))
            ? _reader.GetInt32(_reader.GetOrdinal(name))
            : null;
    }

    public long? GetNullableInt64(string name)
    {
        return !_reader.IsDBNull(_reader.GetOrdinal(name))
            ? _reader.GetInt64(_reader.GetOrdinal(name))
            : null;
    }

    public int GetOrdinal(string name)
    {
        return _reader.GetOrdinal(name);
    }

    public DataTable? GetSchemaTable()
    {
        return _reader.GetSchemaTable();
    }

    public string GetString(string name)
    {
        return _reader.GetString(_reader.GetOrdinal(name));
    }

    public string GetString(int i)
    {
        return _reader.GetString(i);
    }

    public object GetValue(int i)
    {
        return _reader.GetValue(i);
    }

    public int GetValues(object[] values)
    {
        return _reader.GetValues(values);
    }

    public bool IsDBNull(int i)
    {
        return _reader.IsDBNull(i);
    }

    public bool IsNull(string name)
    {
        return _reader.IsDBNull(_reader.GetOrdinal(name));
    }

    public bool NextResult()
    {
        return _reader.NextResult();
    }

    public abstract Task NextResultAsync();

    public bool Read()
    {
        return _reader.Read();
    }

    public abstract Task<bool> ReadAsync();

    protected virtual void Dispose(bool disposing)
    {
        if (disposing)
        {
            if (_reader is not null)
                _reader.Dispose();
        }
    }
}
