using Csla.Core;
using Csla.Rules;
using System.Collections.Generic;

namespace Ytg.Framework.Rules;

public class NumericIsRequiredWhen<T> : BusinessRule
{
    public T ComparePropertyIsValue { get; set; }
    public IPropertyInfo CompareProperty { get; set; }

    public NumericIsRequiredWhen(IPropertyInfo primaryProperty,
                        IPropertyInfo compareProperty,
                        T comparePropertyIsValue)
      : base(primaryProperty)
    {
        CompareProperty = compareProperty;
        ComparePropertyIsValue = comparePropertyIsValue;

        InputProperties.Add(primaryProperty);
        InputProperties.Add(compareProperty);
    }

    protected override void Execute(IRuleContext context)
    {
        if (context.InputPropertyValues[CompareProperty] is null)
        {
            context.AddSuccessResult(false);
            return;
        }

        var compareValue = (T)context.InputPropertyValues[CompareProperty]!;
        var rawPrimary = context.InputPropertyValues[PrimaryProperty!];
        var primaryValue = rawPrimary is null ? 0 : (int)rawPrimary;

        var result = EqualityComparer<T>.Default.Equals(compareValue, ComparePropertyIsValue);

        if (result)
        {
            if (primaryValue == 0)
            {
                context.AddErrorResult($"The {PrimaryProperty!.FriendlyName} is required when {CompareProperty.FriendlyName} is {ComparePropertyIsValue}");
            }
            else
            {
                context.AddSuccessResult(false);
            }
        }
        else
        {
            context.AddSuccessResult(false);
        }
    }
}
