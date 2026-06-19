using Csla.Core;
using Csla.Rules;
using Ytg.Framework.Rules.Dates;

namespace Ytg.Framework.Tests.Rules.Dates;

internal class TestableMinDurationBetweenDatesRule : MinDurationBetweenDatesRule
{
    public TestableMinDurationBetweenDatesRule(IPropertyInfo fromDateProperty, 
        IPropertyInfo toDateProperty,
        int minDays, 
        int priority) : base(fromDateProperty, toDateProperty, minDays, priority)
    {
    }

    public void TestExecute(IRuleContext context)
    {
        Execute(context);
    }
}
