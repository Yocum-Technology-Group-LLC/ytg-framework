using Csla.Core;
using Csla.Rules;
using System;

namespace Ytg.Framework.Rules.Dates;

/// <summary>
/// This rule assumes that the StartDate begins at midnight and the EndDate ends at midnight.
/// So, if the StartDate is 1/1/2020 and the EndDate is 1/2/2020, the duration is 2 days.
///
/// The "duration" minimum timeframe is one day, hours don't come in to play.
/// </summary>
public class MinDurationBetweenDatesRule : BusinessRule
{
    private readonly IPropertyInfo _fromDateProperty;
    private readonly IPropertyInfo _toDateProperty;
    private readonly int _minDays;

    public MinDurationBetweenDatesRule(IPropertyInfo fromDateProperty,
            IPropertyInfo toDateProperty,
            int minDays,
            int priority)
      : base()
    {
        _fromDateProperty = fromDateProperty;
        _toDateProperty = toDateProperty;
        _minDays = minDays;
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
            if (duration.Days + 1 < _minDays)
            {
                context.AddErrorResult($"The from date and to date duration must be at least a duration of {_minDays} days.");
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
