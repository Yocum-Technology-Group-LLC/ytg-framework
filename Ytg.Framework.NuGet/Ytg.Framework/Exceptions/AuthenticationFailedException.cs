using System;

namespace Ytg.Framework.Exceptions;

[Serializable]
public class AuthenticationFailedException : Exception
{
    public AuthenticationFailedException(string message)
        : base(message)
    {
    }
    public AuthenticationFailedException(string format, params object[] args)
        : this(string.Format(format, args))
    {
    }
}
