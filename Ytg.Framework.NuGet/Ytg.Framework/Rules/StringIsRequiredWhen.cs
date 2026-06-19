using Csla;
using Csla.Core;
using Csla.Rules;
using System.Collections.Generic;

namespace Ytg.Framework.Rules;

public class StringIsRequiredWhen<T> : BusinessRule
{
    public T ComparePropertyIsValue { get; set; }
    public IPropertyInfo CompareProperty { get; set; }
    public bool ApplyOnlyToNew { get; set; } = false;

    public StringIsRequiredWhen(IPropertyInfo primaryProperty,
                        IPropertyInfo compareProperty,
                        T comparePropertyIsValue,
                        bool applyOnlyToNew = false)
      : base(primaryProperty)
    {
        CompareProperty = compareProperty;
        ComparePropertyIsValue = comparePropertyIsValue;
        ApplyOnlyToNew = applyOnlyToNew;

        InputProperties.Add(primaryProperty);
        InputProperties.Add(compareProperty);
    }

    protected override void Execute(IRuleContext context)
    {
        if (ApplyOnlyToNew && !((BusinessBase)context.Target!).IsNew)
        {
            context.AddSuccessResult(true);
            return;
        }

        var compareValue = (T)context.InputPropertyValues[CompareProperty]!;
        var primaryValue = (string?)context.InputPropertyValues[PrimaryProperty!];

        bool compareIsValueIsNullOrWhitespace = typeof(T) == typeof(string) && string.IsNullOrWhiteSpace(compareValue as string);
        var result = EqualityComparer<T>.Default.Equals(compareValue, ComparePropertyIsValue);

        if (result)
        {
            string compareValueDescription = compareIsValueIsNullOrWhitespace ? "null or whitespace" : ComparePropertyIsValue?.ToString() ?? string.Empty;

            if (string.IsNullOrEmpty(primaryValue))
            {
                context.AddErrorResult($"The {PrimaryProperty!.FriendlyName} is required when {CompareProperty.FriendlyName} is {compareValueDescription}");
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
