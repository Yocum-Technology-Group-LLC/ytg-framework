using Csla.Core;
using Csla.Rules;
using System.Collections.Generic;
using System.Linq;

namespace Ytg.Framework.Rules;

public class AllowedValuesRule<T> : BusinessRule
{
    private readonly IEnumerable<T> _allowedValues;

    public AllowedValuesRule(IPropertyInfo primaryProperty,
        IEnumerable<T> allowedValues,
        int priority)
        : base(primaryProperty)
    {
        InputProperties.Add(primaryProperty);
        _allowedValues = allowedValues;
        Priority = priority;
    }

    protected override void Execute(IRuleContext context)
    {
        var value = (T)context.InputPropertyValues[PrimaryProperty!]!;

        if (!_allowedValues.Contains(value))
        {
            context.AddErrorResult(PrimaryProperty, $"{PrimaryProperty.FriendlyName} has an invalid value.");
        }
        else
        {
            context.AddSuccessResult(false);
        }
    }
}
