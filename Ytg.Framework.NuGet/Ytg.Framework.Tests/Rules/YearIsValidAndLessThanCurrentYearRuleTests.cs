using Csla;
using Csla.Configuration;
using Csla.Core;
using Csla.Rules;
using Microsoft.Extensions.DependencyInjection;

namespace Ytg.Framework.Tests.Rules;

[TestFixture]
public class YearIsValidAndLessThanCurrentYearRuleTests
{
    [Test]
    public void YearIsValidAndLessThanCurrentYearRule_Should_Pass_When_YearIsValidAndLessThanCurrentYear()
    {
        // Arrange
        var primaryProperty = new PropertyInfo<string>("Year");
        var model = new YearValidTestModel { Year = "2022" };
        var propertyValues = new Dictionary<IPropertyInfo, object?> { { primaryProperty, model.Year } };
        var rule = new TestableYearIsValidAndLessThanCurrentYearRule(primaryProperty);

        var services = new ServiceCollection();
        services.AddCsla();
        using var scope = services.BuildServiceProvider().CreateScope();
        var applicationContext = scope.ServiceProvider.GetRequiredService<ApplicationContext>();
        var context = new RuleContext(applicationContext, _ => { }, rule, model, propertyValues);

        // Act
        rule.TestExecute(context);

        // Assert
        Assert.That(context.Results, Has.Count.EqualTo(1));
        var result = context.Results[0];
        Assert.That(result.Severity, Is.EqualTo(RuleSeverity.Success));
    }

    [Test]
    public void YearIsValidAndLessThanCurrentYearRule_Should_Fail_When_YearIsNotValid()
    {
        // Arrange
        var primaryProperty = new PropertyInfo<string>("Year");
        var model = new YearValidTestModel { Year = "22" };
        var propertyValues = new Dictionary<IPropertyInfo, object?> { { primaryProperty, model.Year } };
        var rule = new TestableYearIsValidAndLessThanCurrentYearRule(primaryProperty);

        var services = new ServiceCollection();
        services.AddCsla();
        using var scope = services.BuildServiceProvider().CreateScope();
        var applicationContext = scope.ServiceProvider.GetRequiredService<ApplicationContext>();
        var context = new RuleContext(applicationContext, _ => { }, rule, model, propertyValues);

        // Act
        rule.TestExecute(context);

        // Assert
        Assert.That(context.Results, Has.Count.EqualTo(1));
        var result = context.Results[0];
        Assert.That(result.Severity, Is.EqualTo(RuleSeverity.Error));
        Assert.That(result.Description, Is.EqualTo("The Year must be a valid year."));
    }

    [Test]
    public void YearIsValidAndLessThanCurrentYearRule_Should_Fail_When_YearIsGreaterThanCurrentYear()
    {
        // Arrange
        var primaryProperty = new PropertyInfo<string>("Year");
        var model = new YearValidTestModel { Year = $"{DateTime.Now.Year + 1}" };
        var propertyValues = new Dictionary<IPropertyInfo, object?> { { primaryProperty, model.Year } };
        var rule = new TestableYearIsValidAndLessThanCurrentYearRule(primaryProperty);

        var services = new ServiceCollection();
        services.AddCsla();
        using var scope = services.BuildServiceProvider().CreateScope();
        var applicationContext = scope.ServiceProvider.GetRequiredService<ApplicationContext>();
        var context = new RuleContext(applicationContext, _ => { }, rule, model, propertyValues);

        // Act
        rule.TestExecute(context);

        // Assert
        Assert.That(context.Results, Has.Count.EqualTo(1));
        var result = context.Results[0];
        Assert.That(result.Severity, Is.EqualTo(RuleSeverity.Error));
        Assert.That(result.Description, Is.EqualTo("The Year must be less than or equal to the current year."));
    }
}
