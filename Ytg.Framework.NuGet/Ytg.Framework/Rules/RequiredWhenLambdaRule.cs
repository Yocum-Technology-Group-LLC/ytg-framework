using Csla.Core;
using Csla.Rules;
using System;

namespace Ytg.Framework.Rules;

public class RequiredWhenLambdaRule : BusinessRule
{
    private readonly Func<object?, bool> _validationLambda;

    public RequiredWhenLambdaRule(IPropertyInfo primaryProperty, Func<object?, bool> validationLambda)
        : base(primaryProperty)
    {
        _validationLambda = validationLambda;
        InputProperties.Add(primaryProperty);
    }

    protected override void Execute(IRuleContext context)
    {
        var primaryPropertyValue = context.InputPropertyValues[PrimaryProperty!];

        if (!_validationLambda(primaryPropertyValue))
        {
            context.AddErrorResult(PrimaryProperty, "Custom validation failed.");
        }
    }
}
