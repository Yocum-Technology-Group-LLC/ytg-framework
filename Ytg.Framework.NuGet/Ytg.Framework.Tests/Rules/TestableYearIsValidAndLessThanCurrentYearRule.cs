using Csla.Core;
using Csla.Rules;
using Ytg.Framework.Rules;

namespace Ytg.Framework.Tests.Rules;

public class TestableYearIsValidAndLessThanCurrentYearRule : YearIsValidAndLessThanCurrentYearRule
{
    public TestableYearIsValidAndLessThanCurrentYearRule(IPropertyInfo primaryProperty)
        : base(primaryProperty)
    {
    }

    public void TestExecute(IRuleContext context)
    {
        Execute(context);
    }
}
