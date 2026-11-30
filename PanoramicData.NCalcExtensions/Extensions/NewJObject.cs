namespace PanoramicData.NCalcExtensions.Extensions;

/// <summary>
/// Used to provide IntelliSense in Monaco editor
/// </summary>
public partial interface IFunctionPrototypes
{
	[DisplayName("jObject")]
	[Description("Creates and returns a new JObject instance with the given properties.")]
	JArray NewJObject(
		[Description("Interlaced keys and values. You must provide an even number of parameters, and names must evaluate to strings.")]
		params object[] props
	);

	[DisplayName("setProperties")]
	[Description("Adds properties to an existing object and returns it as a JObject. A property it already has cannot be set again.")]
	JObject SetProperties(
		[Description("The original object.")]
		object original,
		[Description("Interlaced names and values. You must provide an even number of them, and names must evaluate to strings.")]
		params object[] properties
	);
}

internal static class NewJObject
{
	internal static void Evaluate(FunctionEventArgs functionArgs)
	{
		if (functionArgs.Parameters.Count % 2 != 0)
		{
			throw new FormatException($"{ExtensionFunction.NewJObject}() requires an even number of parameters.");
		}

		var parameterIndex = 0;

		// Create an empty JObject
		var jObject = new JObject();
		while (parameterIndex < functionArgs.Parameters.Count)
		{
			if (functionArgs.Parameters.Evaluate(parameterIndex++) is not string key)
			{
				throw new FormatException($"{ExtensionFunction.NewJObject}() requires a string key.");
			}

			if (jObject.ContainsKey(key))
			{
				throw new FormatException($"{ExtensionFunction.NewJObject}() can only define property {key} once.");
			}

			var value = functionArgs.Parameters.Evaluate(parameterIndex++);
			jObject.Add(key, value is null ? JValue.CreateNull() : JToken.FromObject(value));
		}

		functionArgs.Result = jObject;
	}
}

internal static class SetProperties
{
	internal static void Evaluate(FunctionEventArgs functionArgs)
	{
		if (functionArgs.Parameters.Count % 2 == 0)
		{
			throw new FormatException($"{ExtensionFunction.SetProperties}() requires an odd number of parameters.");
		}

		var parameterIndex = 0;

		var original = functionArgs.Parameters.Evaluate(parameterIndex++)
			?? throw new FormatException($"{ExtensionFunction.SetProperties}() first parameter cannot be null.");
		
		var originalAsJObject = original is JObject jObject
			? jObject
			: JObject.FromObject(original);

		// Create an empty JObject
		while (parameterIndex < functionArgs.Parameters.Count)
		{
			if (functionArgs.Parameters.Evaluate(parameterIndex++) is not string key)
			{
				throw new FormatException($"{ExtensionFunction.SetProperties}() requires a string key.");
			}

			if (originalAsJObject.ContainsKey(key))
			{
				throw new FormatException($"{ExtensionFunction.SetProperties}() can only define property {key} once.");
			}

			var value = functionArgs.Parameters.Evaluate(parameterIndex++);
			originalAsJObject.Add(key, value is null ? JValue.CreateNull() : JToken.FromObject(value));
		}

		functionArgs.Result = originalAsJObject;
	}
}

