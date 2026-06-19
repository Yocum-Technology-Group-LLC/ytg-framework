using System;

namespace Ytg.Framework.Exceptions
{
    [Serializable]
    public class DatabaseValidationException : Exception
    {
        public DatabaseValidationException(string message) : base(message)
        {
        }

        public DatabaseValidationException(string format, params object[] args)
            : base(string.Format(format, args))
        { 
        }
    }
}
