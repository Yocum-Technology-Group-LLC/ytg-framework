using System;

namespace Ytg.Framework.Helpers;

public static class EnumExtensions<T>
{
    public static T? ConvertToEnum(dynamic value)
    {
        var result = default(T);
        var tempType = 0;

        //see Note below
        if (value is not null &&
            int.TryParse(value.ToString(), out tempType) &&
            Enum.IsDefined(typeof(T), tempType))
        {
            result = (T)Enum.ToObject(typeof(T), tempType);
        }
        return result;
    }
}
