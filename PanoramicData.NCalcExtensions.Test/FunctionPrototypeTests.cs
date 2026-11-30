using PanoramicData.NCalcExtensions.Extensions;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Reflection;

namespace PanoramicData.NCalcExtensions.Test;

/// <summary>
/// IFunctionPrototypes describes each function by the name an expression calls it by, so a tool listing the functions
/// from it offers names that work.
/// </summary>
public class FunctionPrototypeTests
{
	// Other names for a function whose prototype is under its main name
	private static readonly string[] _aliases = ["capitalise", "humanise", "timespan"];

	private static List<string> FunctionNames()
		=> [.. typeof(ExtensionFunction)
			.GetFields(BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic)
			.Where(field => field.IsLiteral && field.FieldType == typeof(string))
			.Select(field => (string)field.GetRawConstantValue()!)];

	private static List<string> PrototypeNames()
		=> [.. typeof(IFunctionPrototypes).GetMethods()
			.Select(method => method.GetCustomAttribute<DisplayNameAttribute>()?.DisplayName ?? method.Name)];

	[Fact]
	public void EveryFunction_HasAPrototypeByTheNameAnExpressionCalls_UnlessItIsAnAlias()
		=> FunctionNames().Except(_aliases, StringComparer.Ordinal).Should().BeSubsetOf(PrototypeNames());

	[Fact]
	public void EveryPrototype_IsNamedAsAnExpressionCallsIt()
		=> PrototypeNames().Should().BeSubsetOf(FunctionNames());

	[Fact]
	public void EachAlias_IsAFunctionName_WithNoPrototypeOfItsOwn()
	{
		FunctionNames().Should().Contain(_aliases);
		PrototypeNames().Should().NotContain(_aliases);
	}

	[Fact]
	public void TheCorrectedNames_AreOnesAnExpressionCanCall()
	{
		new ExtendedExpression("isNullOrWhiteSpace(' ')").Evaluate().Should().Be(true);
		new ExtendedExpression("trim(' a ')").Evaluate().Should().Be("a");
		new ExtendedExpression("extend(jObject('a', 1), list('b', 2))").Evaluate().Should().BeOfType<JObject>().Which["b"]!.Value<int>().Should().Be(2);
		new ExtendedExpression("setProperties(jObject('a', 1), 'b', 2)").Evaluate().Should().BeOfType<JObject>().Which["b"]!.Value<int>().Should().Be(2);
	}
}
