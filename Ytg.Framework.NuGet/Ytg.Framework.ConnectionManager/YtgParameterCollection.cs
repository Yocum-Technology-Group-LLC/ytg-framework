using System.Collections;
using System.Data;

namespace Ytg.Framework.ConnectionManager;

public abstract class YtgParameterCollectionBase : IYtgParameterCollection
{
    protected IDbCommand _command;
    protected YtgParameterCollectionBase() { }

    protected IDbCommand Command
    {
        get
        {
            return _command;
        }
    }
    public object this[string parameterName]
    {
        get { return _command.Parameters[parameterName]; }
        set { _command.Parameters[parameterName] = value; }
    }
    public int Count
    {
        get { return _command.Parameters.Count; }
    }

    public bool IsFixedSize
    {
        get
        {
            return _command.Parameters.IsFixedSize;    
        }
    }
    public bool IsReadOnly
    {
        get
        {
            return _command.Parameters.IsReadOnly;
        }
    }

    public bool IsSynchronized
    {
        get
        {
            return _command.Parameters.IsSynchronized;
        }
    }

    public object SyncRoot
    {
        get
        {
            return _command.Parameters.SyncRoot;
        }
    }

    public object? this[int index]
    {
        get
        {
            return _command.Parameters[index];
        }
        set
        {
            _command.Parameters[index] = value;
        }
    }
    
    public abstract void AddWithValue(string parameterName, object value);
    public abstract void AddWithValue(string parameterName, object value, ParameterDirection direction);

    public void Clear()
    {
        _command.Parameters.Clear();
    }

    public IEnumerator GetEnumerator()
    {
        return _command.Parameters.GetEnumerator();
    }

    public bool Contains(string parameterName)
    {
        return _command.Parameters.Contains(parameterName);
    }

    public int IndexOf(string parameterName)
    {
        return _command.Parameters.IndexOf(parameterName);
    }

    public void RemoveAt(string parameterName)
    {
        _command.Parameters.RemoveAt(parameterName);
    }

    public int Add(object? value)
    {
        return _command.Parameters.Add(value);
    }

    public bool Contains(object? value)
    {
        return _command.Parameters.Contains(value);
    }

    public int IndexOf(object? value)
    {
        return _command.Parameters.IndexOf(value);
    }

    public void Insert(int index, object? value)
    {
        _command.Parameters.Insert(index, value);
    }

    public void Remove(object? value)
    {
        _command.Parameters.Remove(value);
    }

    public void RemoveAt(int index)
    {
        _command.Parameters.RemoveAt(index);
    }

    public void CopyTo(Array array, int index)
    {
        _command.Parameters.CopyTo(array, index);
    }
}
