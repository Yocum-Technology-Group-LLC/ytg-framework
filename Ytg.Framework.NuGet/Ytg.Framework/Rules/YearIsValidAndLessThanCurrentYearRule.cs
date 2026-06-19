using Csla.Core;
using Csla.Rules;
using System;
using System.Text.RegularExpressions;

namespace Ytg.Framework.Rules;

public class YearIsValidAndLessThanCurrentYearRule : BusinessRule
{
    public YearIsValidAndLessThanCurrentYearRule(IPropertyInfo primaryProperty)
      : base(primaryProperty)
    {
        InputProperties.Add(primaryProperty);
    }

    protected override void Execute(IRuleContext context)
    {
        var rawValue = context.InputPropertyValues[PrimaryProperty!]?.ToString();
        var regex = new Regex(@"^\d{4}$");

        if (rawValue is not null && regex.IsMatch(rawValue))
        {
            var year = int.Parse(rawValue);
            if (year > DateTime.Now.Year)
            {
                context.AddErrorResult($"The {PrimaryProperty.FriendlyName} must be less than or equal to the current year.");
            }
            else
            {
                context.AddSuccessResult(false);
            }
        }
        else
        {
            context.AddErrorResult($"The {PrimaryProperty.FriendlyName} must be a valid year.");
        }
    }
}
