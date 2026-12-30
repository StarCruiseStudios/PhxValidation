// -----------------------------------------------------------------------------
//  <copyright file="DifferencesTest.cs" company="Star Cruise Studios LLC">
//      Copyright (c) 2026 Star Cruise Studios LLC. All rights reserved.
//      Licensed under the Apache License, Version 2.0.
//      See http://www.apache.org/licenses/LICENSE-2.0 for full license information.
//  </copyright>
// -----------------------------------------------------------------------------

namespace Phx.Validation {
    using System.Collections.Generic;
    using System.Linq;
    using NUnit.Framework;
    using Phx.Test;

    [TestFixture]
    [FixtureLifeCycle(LifeCycle.InstancePerTestCase)]
    [Parallelizable(ParallelScope.All)]
    public class DifferencesTest : LoggingTestClass {
        private static string MessageOf(ValidationResult result) {
            return ((FailureResult)result).Cause.Message;
        }

        [Test]
        public void LongTextsShowWhereTheyDiffer() {
            var start = Given("Two lines and a part of the third", () => "first\nsecond\n" + new string('a', 30));
            var actual = Given("A text that starts with them", () => start + "X" + new string('b', 50));
            var expected = Given("Another text that starts with them", () => start + "Y");

            var message = When("They are compared", () => MessageOf(actual.IsEqualTo(expected)));

            Then("The failure points to the first difference",
                    $"The value <{actual}> did not match expected value <{expected}>."
                    + "\nThe texts differ at index 43 (line 3, column 31):"
                    + $"\n  actual:   ...{new string('a', 20)}X{new string('b', 39)}..."
                    + $"\n  expected: ...{new string('a', 20)}Y",
                    text => Verify.That(message.IsEqualTo(text)));
        }

        [TestCase("a\nb", "a\nc", "index 2 (line 2, column 1):\n  actual:   a\\nb\n  expected: a\\nc")]
        [TestCase("a\r\nb", "a\nb", "index 1 (line 1, column 2):\n  actual:   a\\r\\nb\n  expected: a\\nb")]
        [TestCase("a\n", "a", "index 1 (line 1, column 2):\n  actual:   a\\n\n  expected: a")]
        [TestCase("\n", "b", "index 0 (line 1, column 1):\n  actual:   \\n\n  expected: b")]
        public void LineBreaksAreVisible(string first, string second, string difference) {
            var actual = Given("A text", () => first);
            var expected = Given("Another text", () => second);

            var message = When("They are compared", () => MessageOf(actual.IsEqualTo(expected)));

            Then("The failure shows the line breaks", $"\nThe texts differ at {difference}",
                    end => Verify.That(message.EndsWithSubstring(end)));
        }

        [Test]
        public void ShortTextsHaveNoFurtherLine() {
            var actual = Given("A short text", () => "abc");
            var expected = Given("Another short text", () => "abd");

            var message = When("They are compared", () => MessageOf(actual.IsEqualTo(expected)));

            Then("The failure shows only the values", "The value <abc> did not match expected value <abd>.",
                    text => Verify.That(message.IsEqualTo(text)));
        }

        [Test]
        public void LongListsShowWhereTheyDiffer() {
            var actual = Given("A list of numbers", () => Enumerable.Range(0, 20).ToList());
            var expected = Given("The same list with another number at index 12", () => {
                var list = actual.ToList();
                list[12] = 99;
                return list;
            });

            var message = When("They are compared", () => MessageOf(actual.IsEqualTo(expected)));

            Then("The failure names the place and both elements",
                    "\nThe lists differ at index 12: actual '12', expected '99'.",
                    end => Verify.That(message.EndsWithSubstring(end)));
        }

        [Test]
        public void AListThatStartsWithTheOtherShowsBothSizes() {
            var actual = Given("An array of 3 texts", () => new[] { "a", "b", "c" });
            var expected = Given("An array of 6 texts that starts with them", () => new[] { "a", "b", "c", "d", "e", "f" });

            var message = When("They are compared", () => MessageOf(actual.IsEqualTo(expected)));

            Then("The failure names both sizes",
                    "\nThe lists differ at index 3: actual has 3 elements, expected has 6.",
                    end => Verify.That(message.EndsWithSubstring(end)));
        }

        [Test]
        public void ShortListsHaveNoFurtherLine() {
            var actual = Given("A list of 2 numbers", () => new List<int> { 1, 2 });
            var expected = Given("Another list of 2 numbers", () => new List<int> { 1, 3 });

            var message = When("They are compared", () => MessageOf(actual.IsEqualTo(expected)));

            Then("The failure has only one line", () => Verify.That("\n".IsNotIn(message)));
        }
    }
}
