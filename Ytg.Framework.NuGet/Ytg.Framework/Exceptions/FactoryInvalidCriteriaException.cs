using System;

namespace Ytg.Framework.Exceptions;

[Serializable]
public class FactoryInvalidCriteriaException : Exception
{
    public FactoryInvalidCriteriaException(string message)
        : base(message)
    {
    }

    public FactoryInvalidCriteriaException(string format, params object[] args)
        : this(string.Format(format, args))
    {
    }
}
