using System;

namespace Ytg.Framework.Exceptions;

[Serializable]
public class DatabaseOperationException : Exception
{
    public int Code { get; set; }

    public DatabaseOperationException(int code,
                string message)
        : base(message)
    {
        Code = code;
    }
}