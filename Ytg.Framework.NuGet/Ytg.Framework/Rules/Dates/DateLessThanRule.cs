using Csla.Core;
using Csla.Rules;
using System;

namespace Ytg.Framework.Rules.Dates;

public class DateLessThanRule : BusinessRule
{
    public IPropertyInfo DateCompareProperty { get; set; }

    public DateLessThanRule(IPropertyInfo primaryProperty, IPropertyInfo dateCompareProperty)
      : base(primaryProperty)
    {
        DateCompareProperty = dateCompareProperty;
        InputProperties.Add(primaryProperty);
        InputProperties.Add(dateCompareProperty);
    }

    protected override void Execute(IRuleContext context)
    {
        var compareDateTime = context.InputPropertyValues[DateCompareProperty!] as DateTime? ?? DateTime.MinValue;
        var primaryValue = context.InputPropertyValues[PrimaryProperty!] as DateTime? ?? DateTime.MinValue;

        if (primaryValue < compareDateTime)
        {
            context.AddSuccessResult(false);
        }
        else
        {
            context.AddErrorResult($"The {PrimaryProperty.FriendlyName} must be less than {DateCompareProperty.FriendlyName}.");
        }
    }
}
