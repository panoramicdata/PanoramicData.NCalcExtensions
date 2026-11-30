using System.Collections;

namespace PanoramicData.NCalcExtensions.Test;

/// <summary>
/// #83 IterateParameters evaluates an expression once for each item of its list parameters. store() and retrieve()
/// share one storage between an expression and the lambdas it creates, which the storage's own parameter must not
/// break.
/// </summary>
public class IterateParametersTests
{
	private static List<object?> Items(object? result) => [.. ((IEnumerable)result!).Cast<object?>()];

	[Fact]
	public void AListParameter_IsEvaluatedForEachItem()
	{
		var expression = new ExtendedExpression("x * 2", ExpressionOptions.IterateParameters | ExpressionOptions.NoCache, CultureInfo.InvariantCulture);
		expression.Parameters["x"] = new List<object> { 1, 2, 3 };

		Items(expression.Evaluate()).Should().Equal(2, 4, 6);
	}

	[Fact]
	public void TwoListParameters_AreEvaluatedItemByItem_InStep()
	{
		var expression = new ExtendedExpression("x * y", ExpressionOptions.IterateParameters | ExpressionOptions.NoCache, CultureInfo.InvariantCulture);
		expression.Parameters["x"] = new[] { 1, 2, 3 };
		expression.Parameters["y"] = new[] { 10, 20, 30 };

		Items(expression.Evaluate()).Should().Equal(10, 40, 90);
	}

	[Fact]
	public void AValueStoredInsideALambda_IsRetrievedOutsideIt()
		=> new ExtendedExpression("all(list(1, 2, 3), 'n', 'store(\\'last\\', n)') && retrieve('last') == 3")
			.Evaluate()
			.Should()
			.Be(true);

	[Fact]
	public void AValueStoredOutsideALambda_IsRetrievedInsideIt()
		=> new ExtendedExpression("store('factor', 10) && sum(list(1, 2), 'n', 'n * retrieve(\\'factor\\')') == 30")
			.Evaluate()
			.Should()
			.Be(true);

	[Fact]
	public void AStorageDictionaryPutInTheParametersDirectly_IsStillUsed()
	{
		var expression = new ExtendedExpression("retrieve('k')");
		expression.Parameters[BaseExtendedExpression.StorageDictionaryParameterName] = new Dictionary<string, object?> { ["k"] = 5 };

		expression.Evaluate().Should().Be(5);
	}
}
