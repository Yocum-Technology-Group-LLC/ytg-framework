using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Data.Common;

namespace Ytg.Framework.Exceptions;

public sealed class YtgDatabaseException : DbException
{
    private readonly ImmutableArray<string> _errors;
    
    public IEnumerable<string> Errors
    {
        get => _errors;
        init => _errors = [..value];
    }

    public YtgDatabaseException()
    {
    }
    
    public YtgDatabaseException(string Message) : base(Message)
    {
    }

    public YtgDatabaseException(string Message, int ErrorCode) : base(Message, ErrorCode)
    {
    }

    public YtgDatabaseException(string Message, Exception InnerException) : base(Message, InnerException)
    {
    }
}
