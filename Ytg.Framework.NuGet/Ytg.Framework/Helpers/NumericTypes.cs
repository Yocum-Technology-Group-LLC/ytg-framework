using System;
using System.Collections.Generic;

namespace Ytg.Framework.Helpers;

public static class NumericTypes
{
    private static HashSet<Type> _numericTypes = new HashSet<Type>();

    #region Construction

    static NumericTypes()
    {
        #region Numeric Types Mapping

        _numericTypes.Add(typeof(byte));
        _numericTypes.Add(typeof(byte?));
        _numericTypes.Add(typeof(sbyte));
        _numericTypes.Add(typeof(sbyte?));
        _numericTypes.Add(typeof(short));
        _numericTypes.Add(typeof(short?));
        _numericTypes.Add(typeof(ushort));
        _numericTypes.Add(typeof(ushort?));
        _numericTypes.Add(typeof(int));
        _numericTypes.Add(typeof(int?));
        _numericTypes.Add(typeof(uint));
        _numericTypes.Add(typeof(uint?));
        _numericTypes.Add(typeof(long));
        _numericTypes.Add(typeof(long?));
        _numericTypes.Add(typeof(ulong));
        _numericTypes.Add(typeof(ulong?));
        _numericTypes.Add(typeof(float));
        _numericTypes.Add(typeof(float?));
        _numericTypes.Add(typeof(double));
        _numericTypes.Add(typeof(double?));
        _numericTypes.Add(typeof(decimal));
        _numericTypes.Add(typeof(decimal?));

        #endregion
    }

    #endregion

    public static bool IsNumericType(Type type)
    {
        return _numericTypes.Contains(type);
    }
}
