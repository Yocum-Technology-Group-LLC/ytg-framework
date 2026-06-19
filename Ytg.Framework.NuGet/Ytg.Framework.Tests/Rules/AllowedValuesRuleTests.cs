using Csla;
using Csla.Configuration;
using Csla.Core;
using Csla.Rules;
using Microsoft.Extensions.DependencyInjection;

namespace Ytg.Framework.Tests.Rules;

[TestFixture]
public class AllowedValuesRuleTests
{
    [Test]
    public void AllowedValuesRule_Should_Pass_WhenStringValueIsInAllowedValues()
    {
        var primaryProperty = new PropertyInfo<string>("prop");
        var prop = "valueA";
        var allowedValues = new[] { "valueA", "valueB" };
        var propertyValues = new Dictionary<IPropertyInfo, object?> { { primaryProperty, prop } };

        var rule = new TestableAllowedValuesRule<string>(primaryProperty, allowedValues, 1);

        var services = new ServiceCollection();
        services.AddCsla();
        using var scope = services.BuildServiceProvider().CreateScope();
        var applicationContext = scope.ServiceProvider.GetRequiredService<ApplicationContext>();
        var context = new RuleContext(applicationContext, _ => { }, rule, null, propertyValues);

        rule.TestExecute(context);

        Assert.That(context.Results, Has.Count.EqualTo(1));
        var result = context.Results[0];
        Assert.That(result.Severity, Is.EqualTo(RuleSeverity.Success));
    }

    [Test]
    public void AllowedValuesRule_Should_Pass_WhenIntValueIsInAllowedValues()
    {
        var primaryProperty = new PropertyInfo<int>("prop");
        var prop = 456;
        var allowedValues = new[] { 123, 456, 789 };
        var propertyValues = new Dictionary<IPropertyInfo, object?> { { primaryProperty, prop } };

        var rule = new TestableAllowedValuesRule<int>(primaryProperty, allowedValues, 1);

        var services = new ServiceCollection();
        services.AddCsla();
        using var scope = services.BuildServiceProvider().CreateScope();
        var applicationContext = scope.ServiceProvider.GetRequiredService<ApplicationContext>();
        var context = new RuleContext(applicationContext, _ => { }, rule, null, propertyValues);

        rule.TestExecute(context);

        Assert.That(context.Results, Has.Count.EqualTo(1));
        var result = context.Results[0];
        Assert.That(result.Severity, Is.EqualTo(RuleSeverity.Success));
    }

    [Test]
    public void AllowedValuesRule_Should_Fail_WhenValueIsNotInAllowedValues()
    {
        var primaryProperty = new PropertyInfo<int>("prop", "Friendly Name");
        var prop = 987;
        var allowedValues = new[] { 123, 456, 789 };
        var propertyValues = new Dictionary<IPropertyInfo, object?> { { primaryProperty, prop } };

        var rule = new TestableAllowedValuesRule<int>(primaryProperty, allowedValues, 1);

        var services = new ServiceCollection();
        services.AddCsla();
        using var scope = services.BuildServiceProvider().CreateScope();
        var applicationContext = scope.ServiceProvider.GetRequiredService<ApplicationContext>();
        var context = new RuleContext(applicationContext, _ => { }, rule, null, propertyValues);

        rule.TestExecute(context);

        Assert.That(context.Results, Has.Count.EqualTo(1));
        var result = context.Results[0];
        Assert.That(result.Severity, Is.EqualTo(RuleSeverity.Error));
        Assert.That(result.Description, Is.EqualTo($"{primaryProperty.FriendlyName} has an invalid value."));
    }
}
