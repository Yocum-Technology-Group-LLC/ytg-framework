using Csla.Core;
using Csla.Rules;
using Ytg.Framework.Rules;

namespace Ytg.Framework.Tests.Rules;

public class TestableAllowedValuesRule<T> : AllowedValuesRule<T>
	{
		public TestableAllowedValuesRule(IPropertyInfo primaryProperty, IEnumerable<T> allowedValues, int priority) 
			: base(primaryProperty, allowedValues, priority)
		{
		}

		public void TestExecute(IRuleContext context)
		{
			Execute(context);
		}
	}
