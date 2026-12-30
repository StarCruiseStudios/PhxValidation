// -----------------------------------------------------------------------------
//  <copyright file="Differences.cs" company="Star Cruise Studios LLC">
//      Copyright (c) 2026 Star Cruise Studios LLC. All rights reserved.
//      Licensed under the Apache License, Version 2.0.
//      See http://www.apache.org/licenses/LICENSE-2.0 for full license information.
//  </copyright>
// -----------------------------------------------------------------------------

namespace Phx.Validation {
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using System.Linq;

    /// <summary> Describes where two long texts or lists that are not equal differ. </summary>
    /// <remarks> KhaosTest describes differences in the same format. </remarks>
    internal static class Differences {
        private const int LONG_TEXT_LENGTH = 40;
        private const int LONG_LIST_SIZE = 5;
        private const int EXCERPT_BEFORE = 20;
        private const int EXCERPT_AFTER = 40;

        /// <summary> Describes the first difference between two values. </summary>
        /// <param name="actual"> The value that was validated. </param>
        /// <param name="expected"> The value that it was compared with. </param>
        /// <returns>
        ///     The description on lines of its own, starting with a line break, or an empty string if the
        ///     values are not long texts or lists, or have no difference that can be shown.
        /// </returns>
        public static string Describe(object? actual, object? expected) {
            if (actual is string actualText && expected is string expectedText) {
                return DescribeTexts(actualText, expectedText);
            }

            var actualList = AsList(actual);
            var expectedList = AsList(expected);
            return actualList != null && expectedList != null
                    ? DescribeLists(actualList, expectedList)
                    : string.Empty;
        }

        private static string DescribeTexts(string actual, string expected) {
            if (!IsLong(actual) && !IsLong(expected)) {
                return string.Empty;
            }

            var index = 0;
            while (index < actual.Length && index < expected.Length && actual[index] == expected[index]) {
                index++;
            }

            if (index == actual.Length && index == expected.Length) {
                return string.Empty;
            }

            // Both texts are the same up to the index, so either one gives the line and the column.
            var line = actual.Take(index).Count(c => c == '\n') + 1;
            var column = index == 0
                    ? 1
                    : index - actual.LastIndexOf('\n', index - 1);
            return $"\nThe texts differ at index {index} (line {line}, column {column}):"
                    + $"\n  actual:   {Excerpt(actual, index)}"
                    + $"\n  expected: {Excerpt(expected, index)}";
        }

        private static string DescribeLists(List<object?> actual, List<object?> expected) {
            if (actual.Count <= LONG_LIST_SIZE && expected.Count <= LONG_LIST_SIZE) {
                return string.Empty;
            }

            var index = 0;
            while (index < actual.Count && index < expected.Count && Equals(actual[index], expected[index])) {
                index++;
            }

            if (index < actual.Count && index < expected.Count) {
                return $"\nThe lists differ at index {index}:"
                        + $" actual '{actual[index] ?? "null"}', expected '{expected[index] ?? "null"}'.";
            }

            return actual.Count == expected.Count
                    ? string.Empty
                    : $"\nThe lists differ at index {index}:"
                    + $" actual has {actual.Count} elements, expected has {expected.Count}.";
        }

        private static bool IsLong(string text) {
            return text.Length > LONG_TEXT_LENGTH || text.Contains('\n') || text.Contains('\r');
        }

        private static string Excerpt(string text, int index) {
            var start = Math.Max(0, index - EXCERPT_BEFORE);
            var end = Math.Min(text.Length, index + EXCERPT_AFTER);
            var excerpt = text.Substring(start, end - start)
                    .Replace("\r", "\\r")
                    .Replace("\n", "\\n");
            return $"{(start > 0 ? "..." : "")}{excerpt}{(end < text.Length ? "..." : "")}";
        }

        // Only types with an order and a known end, as others could differ in order alone, or never end.
        private static List<object?>? AsList(object? value) {
            return value switch {
                IList list => list.Cast<object?>().ToList(),
                IReadOnlyList<object?> list => list.ToList(),
                _ => null
            };
        }
    }
}
