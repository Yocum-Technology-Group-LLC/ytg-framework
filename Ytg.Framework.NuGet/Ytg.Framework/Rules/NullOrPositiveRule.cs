using Csla.Core;
using Csla.Rules;

namespace Ytg.Framework.Rules;

public class NullOrPositiveRule : BusinessRule
{
    public NullOrPositiveRule(IPropertyInfo propertyInfo)
        : base(propertyInfo)
    {
        InputProperties.Add(propertyInfo);
        IsAsync = false;
    }

    protected override void Execute(IRuleContext context)
    {
        var value = (int?)context.InputPropertyValues[PrimaryProperty!];
        if (!value.HasValue)
        {
            return;
        }

        if (value < 0)
        {
            context.AddErrorResult(PrimaryProperty!, $"{PrimaryProperty!.FriendlyName} cannot be a negative number.");
        }
    }
}
