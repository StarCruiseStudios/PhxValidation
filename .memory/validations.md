# Checks

- KhaosTest, the test framework for Kotlin, has the same checks. Where both have one, the name is the same apart from the case
  (`hasSizeOf`, `HasSizeOf`), and so is the text that shows the difference between long texts or lists (`Differences`).
  Change that in both.
- PHX.Test uses the published package of this library, and the tests here use the published package of PHX.Test. So PHX.Test
  can use a new check only after it was published to NuGet.
- FireHawk's tests have extension methods of their own for the same types: `ContainsText`, `StartsWithText`, `EndsWithText`,
  `DoesNotContainText` and `IsSameCollectionAs`. Checks with these names here would make its calls ambiguous.
- `IsIn` takes only `IReadOnlyDictionary`. `Dictionary` also is an `IDictionary`, so with an overload for each no call would compile.
- `IsEqualTo` compares lists by reference, like any other object. The difference is only text that is added to the failure.
