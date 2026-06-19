using Csla;
using Csla.Configuration;
using Csla.Core;
using Csla.Rules;
using Microsoft.Extensions.DependencyInjection;

namespace Ytg.Framework.Tests.Rules.Dates;

[TestFixture]
public class MinDurationBetweenDatesRuleTests
{
    [Test]
    public void MinDurationBetweenDatesRule_Should_Pass_WhenDurationGreaterThan3Days()
    {
        //arrange
        var fromDateProperty = new PropertyInfo<DateTime>("FromDate");
        var fromDate = DateTime.Now.AddDays(-4);
        var toDate = DateTime.Now;
        var toDateProperty = new PropertyInfo<DateTime>("ToDate");
        var propertyValues = new Dictionary<IPropertyInfo, object?> { { fromDateProperty, fromDate }, { toDateProperty, toDate } };

        var model = new DurationBetweenDatesModel { FromDate = fromDate, ToDate = toDate };
        var rule = new TestableMinDurationBetweenDatesRule(fromDateProperty, toDateProperty, 3, 1);

        var services = new ServiceCollection();
        services.AddCsla();
        using var scope = services.BuildServiceProvider().CreateScope();
        var applicationContext = scope.ServiceProvider.GetRequiredService<ApplicationContext>();
        var context = new RuleContext(applicationContext, _ => { }, rule, model, propertyValues);

        //Act
        rule.TestExecute(context);

        Assert.That(context.Results, Has.Count.EqualTo(1));
        var result = context.Results[0];
        Assert.That(result.Severity, Is.EqualTo(RuleSeverity.Success));
    }

    [Test]
    public void MinDurationBetweenDatesRule_Should_Pass_WhenDurationIs3AndMinDaysIs3Days()
    {
        //arrange
        var fromDateProperty = new PropertyInfo<DateTime>("FromDate");
        var fromDate = DateTime.Now.AddDays(-2);
        var toDate = DateTime.Now;
        var toDateProperty = new PropertyInfo<DateTime>("ToDate");
        var propertyValues = new Dictionary<IPropertyInfo, object?> { { fromDateProperty, fromDate }, { toDateProperty, toDate } };

        var model = new DurationBetweenDatesModel { FromDate = fromDate, ToDate = toDate };
        var rule = new TestableMinDurationBetweenDatesRule(fromDateProperty, toDateProperty, 3, 1);

        var services = new ServiceCollection();
        services.AddCsla();
        using var scope = services.BuildServiceProvider().CreateScope();
        var applicationContext = scope.ServiceProvider.GetRequiredService<ApplicationContext>();
        var context = new RuleContext(applicationContext, _ => { }, rule, model, propertyValues);

        //Act
        rule.TestExecute(context);

        Assert.That(context.Results, Has.Count.EqualTo(1));
        var result = context.Results[0];
        Assert.That(result.Severity, Is.EqualTo(RuleSeverity.Success));
    }

    [Test]
    public void MinDurationBetweenDatesRule_Should_Fail_WhenDurationIs2AndMinDaysIs3Days()
    {
        //arrange
        var fromDateProperty = new PropertyInfo<DateTime>("FromDate");
        var fromDate = DateTime.Now.AddDays(-1);
        var toDate = DateTime.Now;
        var toDateProperty = new PropertyInfo<DateTime>("ToDate");
        var propertyValues = new Dictionary<IPropertyInfo, object?> { { fromDateProperty, fromDate }, { toDateProperty, toDate } };

        var model = new DurationBetweenDatesModel { FromDate = fromDate, ToDate = toDate };
        var rule = new TestableMinDurationBetweenDatesRule(fromDateProperty, toDateProperty, 3, 1);

        var services = new ServiceCollection();
        services.AddCsla();
        using var scope = services.BuildServiceProvider().CreateScope();
        var applicationContext = scope.ServiceProvider.GetRequiredService<ApplicationContext>();
        var context = new RuleContext(applicationContext, _ => { }, rule, model, propertyValues);

        //Act
        rule.TestExecute(context);

        Assert.That(context.Results, Has.Count.EqualTo(1));
        var result = context.Results[0];
        Assert.That(result.Severity, Is.EqualTo(RuleSeverity.Error));
        Assert.That(result.Description, Is.EqualTo("The from date and to date duration must be at least a duration of 3 days."));
    }
}
