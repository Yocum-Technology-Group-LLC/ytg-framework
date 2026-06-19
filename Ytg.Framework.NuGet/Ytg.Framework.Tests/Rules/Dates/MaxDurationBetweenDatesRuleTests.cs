using Csla;
using Csla.Configuration;
using Csla.Core;
using Csla.Rules;
using Microsoft.Extensions.DependencyInjection;

namespace Ytg.Framework.Tests.Rules.Dates;

[TestFixture]
public class MaxDurationBetweenDatesRuleTests
{
    [Test]
    public void MaxDurationBetweenDatesRule_Should_Pass_WhenDurationLessThan50Days()
    {
        //arrange
        var fromDateProperty = new PropertyInfo<DateTime>("FromDate");
        var fromDate = DateTime.Now.AddDays(-12);
        var toDate = DateTime.Now;
        var toDateProperty = new PropertyInfo<DateTime>("ToDate");
        var propertyValues = new Dictionary<IPropertyInfo, object?> { { fromDateProperty, fromDate }, { toDateProperty, toDate } };

        var model = new DurationBetweenDatesModel { FromDate = fromDate, ToDate = toDate };
        var rule = new TestableMaxDurationBetweenDatesRule(fromDateProperty, toDateProperty, 50, 1);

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
    public void MaxDurationBetweenDatesRule_Should_Pass_WhenDurationIs50AndMaxDaysIs50Days()
    {
        //arrange
        var fromDateProperty = new PropertyInfo<DateTime>("FromDate");
        var fromDate = DateTime.Now.AddDays(-49);
        var toDate = DateTime.Now;
        var toDateProperty = new PropertyInfo<DateTime>("ToDate");
        var propertyValues = new Dictionary<IPropertyInfo, object?> { { fromDateProperty, fromDate }, { toDateProperty, toDate } };

        var model = new DurationBetweenDatesModel { FromDate = fromDate, ToDate = toDate };
        var rule = new TestableMaxDurationBetweenDatesRule(fromDateProperty, toDateProperty, 50, 1);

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
    public void MaxDurationBetweenDatesRule_Should_Fail_WhenDurationIs51AndMaxDaysIs50Days()
    {
        //arrange
        var fromDateProperty = new PropertyInfo<DateTime>("FromDate");
        var fromDate = DateTime.Now.AddDays(-50);
        var toDate = DateTime.Now;
        var toDateProperty = new PropertyInfo<DateTime>("ToDate");
        var propertyValues = new Dictionary<IPropertyInfo, object?> { { fromDateProperty, fromDate }, { toDateProperty, toDate } };

        var model = new DurationBetweenDatesModel { FromDate = fromDate, ToDate = toDate };
        var rule = new TestableMaxDurationBetweenDatesRule(fromDateProperty, toDateProperty, 50, 1);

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
        Assert.That(result.Description, Is.EqualTo("The from date and to date duration must be less than a duration of 50 days."));
    }
}
