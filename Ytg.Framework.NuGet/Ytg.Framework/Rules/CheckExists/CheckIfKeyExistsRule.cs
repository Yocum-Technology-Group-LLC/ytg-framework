using Csla;
using Csla.Core;
using Csla.Rules;
using System;

namespace Ytg.Framework.Rules.CheckExists;

public class CheckIfKeyExistsRule<TUserId, TDal> : BusinessRule where TDal : ICheckExistsDal
{
    public CheckIfKeyExistsRule(IPropertyInfo primaryProperty, int priority)
        : base(primaryProperty)
    {
        InputProperties.Add(primaryProperty);
        IsAsync = false;
        ProvideTargetWhenAsync = true;
        Priority = priority;
    }

    protected override void Execute(IRuleContext context)
    {
        var propertyValue = context.InputPropertyValues[PrimaryProperty!];
        var target = (IBusinessBase)context.Target!;

        if (target.IsNew)
        {
            if (propertyValue is not null)
            {
                var keyValue = (string)propertyValue!;

                if (string.IsNullOrWhiteSpace(keyValue))
                {
                    context.AddErrorResult(PrimaryProperty, $"The {PrimaryProperty.Name} is required.");
                    return;
                }

                var factory = context.ApplicationContext.GetRequiredService<ICheckExistsCommandFactory<TUserId, TDal>>();
                if (factory is not null)
                {
                    var command = factory.Execute(keyValue);
                    if (command.Exists)
                    {
                        context.AddErrorResult(PrimaryProperty, $"The {PrimaryProperty.FriendlyName} ({keyValue}) value already exists.");
                    }
                }
                else
                {
                    throw new ArgumentNullException($"The commandFactory is null, unable to check if the {PrimaryProperty.FriendlyName} exists.");
                }
            }
        }
    }
}
