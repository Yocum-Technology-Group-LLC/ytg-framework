using System;

namespace Ytg.Framework.Exceptions;

public class IncorrectFieldMappingException : Exception
{
    public string FieldName { get; set; }

    public IncorrectFieldMappingException(string message, string fieldName)
        : base(message)
    {
        FieldName = fieldName;
    }

    public IncorrectFieldMappingException(string fieldName)
        : base($"Could not find the field named {fieldName} in the read operation.")
    {
        FieldName = fieldName;
    }
}
