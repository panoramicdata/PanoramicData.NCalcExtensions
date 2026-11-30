namespace PanoramicData.NCalcExtensions;

/// <summary>
/// The values store() keeps for retrieve(), shared by an expression and the lambdas it creates, which copy its
/// parameters. It is held in the parameters in a type that is not a collection, so IterateParameters does not take it
/// for a list parameter (#83).
/// </summary>
internal sealed class ExpressionStorage(Dictionary<string, object?> values)
{
	internal Dictionary<string, object?> Values { get; } = values;

	/// <summary>The storage in the parameters, or null when there is none. A dictionary put there directly is still used.</summary>
	internal static Dictionary<string, object?>? From(IDictionary<string, object?> parameters)
		=> parameters.TryGetValue(BaseExtendedExpression.StorageDictionaryParameterName, out var value)
			? value switch
			{
				ExpressionStorage storage => storage.Values,
				Dictionary<string, object?> dictionary => dictionary,
				_ => null
			}
			: null;
}
