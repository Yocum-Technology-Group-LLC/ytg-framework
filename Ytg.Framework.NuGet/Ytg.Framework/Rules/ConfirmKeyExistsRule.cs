using Csla;
using Csla.Core;
using Csla.Rules;
using System;
using Ytg.Framework.Rules.CheckExists;

namespace Ytg.Framework.Rules;

public class ConfirmKeyExistsRule<TUserId, TDal> : BusinessRule where TDal : ICheckExistsDal
{
    public ConfirmKeyExistsRule(IPropertyInfo primaryProperty, int priority)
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
                    if (command.Exists == false)
                    {
                        context.AddErrorResult(PrimaryProperty, $"The value provided ({keyValue}) for the {PrimaryProperty.FriendlyName} property is not valid. Not found in the data store.");
                    }
                }
                else
                {
                    throw new ArgumentNullException($"The commandFactory is null, unable to confirm if the value for the {PrimaryProperty.FriendlyName} property exists.");
                }
            }
        }
    }
}
