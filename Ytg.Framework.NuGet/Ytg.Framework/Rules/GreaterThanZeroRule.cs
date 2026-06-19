using Csla.Core;
using Csla.Rules;

namespace Ytg.Framework.Rules;

public class GreaterThanZeroRule : BusinessRule
{
    public GreaterThanZeroRule(IPropertyInfo primaryProperty)
        : base(primaryProperty)
    {
        InputProperties.Add(primaryProperty);
        IsAsync = false;
    }

    protected override void Execute(IRuleContext context)
    {
        var propertyValue = context.InputPropertyValues[PrimaryProperty!] as double?;

        if (!propertyValue.HasValue || propertyValue.Value <= 0)
        {
            context.AddErrorResult(PrimaryProperty, $"{PrimaryProperty.FriendlyName} must be greater than 0.");
        }
    }
}
