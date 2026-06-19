using System;

namespace Ytg.Framework.Exceptions;

[Serializable]
public class DataNotFoundException : Exception
{
    public DataNotFoundException(string message)
        : base(message)
    {
    }
    public DataNotFoundException(string format, params object[] args)
        : this(string.Format(format, args))
    {
    }
}