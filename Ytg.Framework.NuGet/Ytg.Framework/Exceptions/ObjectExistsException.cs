using System;

namespace Ytg.Framework.Exceptions;

[Serializable]
public class ObjectExistsException : Exception
{
    public ObjectExistsException(string objectName)
        : base($"Unable to save. This {objectName} already exists.")
    {

    }

    public ObjectExistsException(string format, params object[] args)
        : this(string.Format(format, args))
    {
    }
}
