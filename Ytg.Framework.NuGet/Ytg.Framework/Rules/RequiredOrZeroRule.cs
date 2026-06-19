using Csla.Core;
using Csla.Rules;
using System;
using Ytg.Framework.Helpers;

namespace Ytg.Framework.Rules;

public class RequiredOrZeroRule : BusinessRule
{
    public RequiredOrZeroRule(IPropertyInfo primaryProperty)
        : base(primaryProperty)
    {
        IsAsync = false;
        InputProperties.Add(primaryProperty);
    }

    private bool IsMissingRequiredNumericType(Type type, object value)
    {
        if (!NumericTypes.IsNumericType(type))
            return false;

        return Convert.ToSingle(value) < 0;
    }

    protected bool IsMissingRequiredOrZero(IRuleContext context, IPropertyInfo property)
    {
        var value = context.InputPropertyValues[property];

        if (value is null ||
            IsMissingRequiredNumericType(property.Type, value) ||
            string.IsNullOrWhiteSpace(value.ToString()))
        {
            return true;
        }

        return false;
    }

    protected override void Execute(IRuleContext context)
    {
        var property = this.PrimaryProperty;

        if (IsMissingRequiredOrZero(context, property!))
        {
            context.AddErrorResult(property, $"{property.FriendlyName} is required.");
        }

        base.Execute(context);
    }
}
