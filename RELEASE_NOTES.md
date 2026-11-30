# Release Notes

Keep upcoming changes under `## Unreleased`.
`PublishWithReleaseNote.ps1` stamps that section with the next NBGV package version,
creates a fresh `## Unreleased` section, commits the file, and then calls `Publish.ps1`.

## Unreleased
- Fixed `ExpressionOptions.IterateParameters` always failing on `ExtendedExpression` with "IEnumerable parameters must have the same number of items" (#83). The storage `store()` and `retrieve()` share is now held in the parameters in a type that is not a collection, so it is no longer taken for a list parameter. `store()` and `retrieve()` still share values between an expression and its lambdas, and still read a storage dictionary put in the parameters directly.
- Fixed the `IFunctionPrototypes` metadata that tools read to list and describe the functions (#84): `isNullOrWhiteSpace()` and `extend()` were described under display names an expression cannot call (`IsNullOrWhiteSpace` and `extendObject`), and `extend()`'s prototype now gives its real return type and second parameter, a list of interlaced names and values. Added prototypes for `setProperties()` and `trim()`, which had none. A test now checks that every function has a prototype by the name an expression calls, unless it is a declared alias (`capitalise`, `humanise`, `timespan`).
- Added an optional third `resolution` parameter to `humanize()` / `humanise()`, naming a time unit to round the output to. The value is rounded half away from zero to a whole number of that unit and nothing finer is shown, so `humanize(0.51428, 'weeks', 'hours')` returns `'3 days 14 hours'` and `humanize(0.51428, 'weeks', 'days')` returns `'4 days'`. `'weeks'` and `'years'` give a single count such as `'1 week'`; `'milliseconds'` adds a milliseconds component. Two-argument calls are unchanged.
- Added public `TimeSpanHumanizer.Humanize(double value, TimeUnit timeUnit, TimeUnit? resolution = null)` and `TimeSpanHumanizer.Humanize(TimeSpan, TimeUnit? resolution = null)`, the implementation behind `humanize()`, so other code can produce identical text. Both throw `OverflowException` for a duration too large to represent.

## 6.1.7 - 2026-08-20
- Fixed `isNull()`, `isNullOrEmpty()`, `isNullOrWhiteSpace()`, `isNaN()` and `isInfinite()` discarding the original exception when converting an unexpected evaluation failure into a `FormatException`. The original is now passed through as `InnerException`, so a caller can distinguish an unbound parameter (`NCalcParameterNotDefinedException`) from a genuine formatting failure such as parsing a non-numeric string. The exception type and message are unchanged, so existing callers are unaffected.

## 6.1.3 - 2026-08-07
- Added `dateTimeIsInWindow('CRON', durationSeconds, 'TimeZone')` returning whether the current instant is within a recurring window that starts at each CRON fire time and lasts `durationSeconds` (start inclusive, end exclusive). Supports 5-field CRON expressions, or 6 fields when including seconds; `'?'` is accepted as `'*'`. The optional timezone (IANA or Windows form) defaults to UTC. Honours the injectable `TimeProvider` for deterministic evaluation. Adds a dependency on Cronos.

## 5.8.64 - 2026-07-12
- Added an optional `TimeProvider` parameter to `ExtendedExpression` and `SimpleExtendedExpression` constructors (default `TimeProvider.System`). When supplied, the time-dependent functions `now()`, `dateTimeIsInPast()` and `dateTimeIsInFuture()` resolve the current instant from the provider instead of `DateTime.UtcNow`, enabling deterministic evaluation at a fixed instant. Behaviour is unchanged when no provider is supplied.

## 5.8.53 - 2026-06-03
## 5.8.49 - 2026-05-21
## 5.8.45 - 2026-05-17
## 5.8.43 - 2026-05-16
- Added optional `outputFormat` parameter to `countBy()` supporting `'JArray'` and `'JObject'` (case-insensitive); default behavior unchanged.
- Enhanced `in()` to accept a list variable or `list()` literal as the haystack in the second parameter position; existing varargs behavior unchanged.
- Added optional `mode` parameter to `substring()` (`'Error'`, `'Empty'`, `'Null'`, `'Clip'`) for out-of-bounds start index handling; default now throws a bounds-specific error instead of a generic type-validation message.
- Fixed multi-key `orderBy()` closure capture bug where all sort keys incorrectly used the last lambda due to LINQ lazy evaluation; multi-key and `jPath`-based sorting now works correctly.

## 5.8.37 - 2026-05-15
- Breaking change: parameter metadata APIs now use `TypedDefinition` instead of `(string TypeName, string Value)` tuples, including `ExtendedExpressionDocument.Parameters` and related definition accessors.
- Added typed parameter and answer definitions using colon-based syntax such as `// x:int:10`, `// y:string?`, and `// answer:string?:null`.
- Added support for simple and nullable aliases including `string`, `string?`, `bool`, `bool?`, `int`, `int?`, `DateTime`, and `Guid`.
- Added explicit distinction between a definition being present and a value being supplied.
- Reserved `null` as the explicit null marker for typed definitions. A literal string value of `"null"` is not supported in this metadata format.
- Reduced parser allocations by moving comment parsing and document analysis to a more direct single-pass pipeline.
- Improved repeated evaluation performance for lambda, regex, and property-access helper functions by reusing parsed expressions and caching reflection/regex lookups.
- Added `PublishWithReleaseNote.ps1` to stamp and commit release notes before versioned publish flows, and updated the release process documentation.