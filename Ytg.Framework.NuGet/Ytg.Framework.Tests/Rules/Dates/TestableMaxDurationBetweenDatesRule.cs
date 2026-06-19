using Csla.Core;
using Csla.Rules;
using Ytg.Framework.Rules.Dates;

namespace Ytg.Framework.Tests.Rules.Dates;

internal class TestableMaxDurationBetweenDatesRule : MaxDurationBetweenDatesRule
{
    public TestableMaxDurationBetweenDatesRule(IPropertyInfo fromDateProperty, 
        IPropertyInfo toDateProperty,
        int maxDays, 
        int priority) : base(fromDateProperty, toDateProperty, maxDays, priority)
    {
    }

    public void TestExecute(IRuleContext context)
    {
        Execute(context);
    }
}
