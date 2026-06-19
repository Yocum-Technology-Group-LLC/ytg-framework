using Csla.Core;
using Csla.Rules;
using System;

namespace Ytg.Framework.Rules.Dates;

/// <summary>
/// This rule assumes that the StartDate begins at midnight and the EndDate ends at midnight.
/// So, if the StartDate is 1/1/2020 and the EndDate is 1/15/2020, the duration is 15 days.
///
/// The "duration" maximum timeframe is one day, hours don't come in to play.
/// </summary>
public class MaxDurationBetweenDatesRule : BusinessRule
{
    private readonly IPropertyInfo _fromDateProperty;
    private readonly IPropertyInfo _toDateProperty;
    private readonly int _maxDays;

    public MaxDurationBetweenDatesRule(IPropertyInfo fromDateProperty,
            IPropertyInfo toDateProperty,
            int maxDays,
            int priority)
      : base()
    {
        _fromDateProperty = fromDateProperty;
        _toDateProperty = toDateProperty;
        _maxDays = maxDays;
        InputProperties.Add(_fromDateProperty);
        InputProperties.Add(_toDateProperty);
        Priority = priority;
    }

    protected override void Execute(IRuleContext context)
    {
        var fromDate = context.InputPropertyValues[_fromDateProperty];
        var toDate = context.InputPropertyValues[_toDateProperty];

        if (fromDate is null || toDate is null)
        {
            context.AddSuccessResult(false);
            return;
        }

        if (fromDate is DateTime fromDateValue &&
            toDate is DateTime toDateValue)
        {
            var duration = toDateValue - fromDateValue;
            if (duration.Days + 1 > _maxDays)
            {
                context.AddErrorResult($"The from date and to date duration must be less than a duration of {_maxDays} days.");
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
