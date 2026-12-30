// -----------------------------------------------------------------------------
//  <copyright file="TextValidationsTest.cs" company="Star Cruise Studios LLC">
//      Copyright (c) 2026 Star Cruise Studios LLC. All rights reserved.
//      Licensed under the Apache License, Version 2.0.
//      See http://www.apache.org/licenses/LICENSE-2.0 for full license information.
//  </copyright>
// -----------------------------------------------------------------------------

namespace Phx.Validation {
    using System.Text.RegularExpressions;
    using NUnit.Framework;
    using Phx.Test;

    [TestFixture]
    [FixtureLifeCycle(LifeCycle.InstancePerTestCase)]
    [Parallelizable(ParallelScope.All)]
    public class TextValidationsTest : LoggingTestClass {
        [TestCase("Hello", "ell", true)]
        [TestCase("Hello", "ELL", false)]
        [TestCase("Hello", "elo", false)]
        [TestCase(null, "ell", false)]
        public void ContainsSubstring(string? text, string search, bool passes) {
            var value = Given("A text", () => text);
            var other = Given("The text to look for", () => search);

            var result = When("It is checked that the first contains the second", () => value.ContainsSubstring(other));

            Then("The value passes only if it should", passes,
                    expected => Verify.That(result.IsSuccess.IsEqualTo(expected)));
        }

        [TestCase("Hello", "ell", true)]
        [TestCase("Hello", "ELL", true)]
        [TestCase("Hello", "elo", false)]
        [TestCase(null, "ell", false)]
        public void ContainsCaseInsensitiveSubstring(string? text, string search, bool passes) {
            var value = Given("A text", () => text);
            var other = Given("The text to look for", () => search);

            var result = When("It is checked that the first contains the second in any case", () => value.ContainsCaseInsensitiveSubstring(other));

            Then("The value passes only if it should", passes,
                    expected => Verify.That(result.IsSuccess.IsEqualTo(expected)));
        }

        [TestCase("Hello", "Hel", true)]
        [TestCase("Hello", "hEL", false)]
        [TestCase("Hello", "ello", false)]
        [TestCase(null, "Hel", false)]
        public void StartsWithSubstring(string? text, string search, bool passes) {
            var value = Given("A text", () => text);
            var other = Given("The text to look for", () => search);

            var result = When("It is checked that the first starts with the second", () => value.StartsWithSubstring(other));

            Then("The value passes only if it should", passes,
                    expected => Verify.That(result.IsSuccess.IsEqualTo(expected)));
        }

        [TestCase("Hello", "Hel", true)]
        [TestCase("Hello", "hEL", true)]
        [TestCase("Hello", "ello", false)]
        [TestCase(null, "Hel", false)]
        public void StartsWithCaseInsensitiveSubstring(string? text, string search, bool passes) {
            var value = Given("A text", () => text);
            var other = Given("The text to look for", () => search);

            var result = When("It is checked that the first starts with the second in any case", () => value.StartsWithCaseInsensitiveSubstring(other));

            Then("The value passes only if it should", passes,
                    expected => Verify.That(result.IsSuccess.IsEqualTo(expected)));
        }

        [TestCase("Hello", "llo", true)]
        [TestCase("Hello", "LLO", false)]
        [TestCase("Hello", "ell", false)]
        [TestCase(null, "llo", false)]
        public void EndsWithSubstring(string? text, string search, bool passes) {
            var value = Given("A text", () => text);
            var other = Given("The text to look for", () => search);

            var result = When("It is checked that the first ends with the second", () => value.EndsWithSubstring(other));

            Then("The value passes only if it should", passes,
                    expected => Verify.That(result.IsSuccess.IsEqualTo(expected)));
        }

        [TestCase("Hello", "llo", true)]
        [TestCase("Hello", "LLO", true)]
        [TestCase("Hello", "ell", false)]
        [TestCase(null, "llo", false)]
        public void EndsWithCaseInsensitiveSubstring(string? text, string search, bool passes) {
            var value = Given("A text", () => text);
            var other = Given("The text to look for", () => search);

            var result = When("It is checked that the first ends with the second in any case", () => value.EndsWithCaseInsensitiveSubstring(other));

            Then("The value passes only if it should", passes,
                    expected => Verify.That(result.IsSuccess.IsEqualTo(expected)));
        }

        [TestCase("ab12", "[a-z]+[0-9]+", RegexOptions.None, true)]
        [TestCase("ab12", "[a-z]+", RegexOptions.None, false)]
        [TestCase("ab12", "[0-9]+", RegexOptions.None, false)]
        [TestCase("ab", "a|ab", RegexOptions.None, true)]
        [TestCase("ab\n", "ab", RegexOptions.None, false)]
        [TestCase("AB", "ab", RegexOptions.IgnoreCase, true)]
        [TestCase("ab", "a b # comment", RegexOptions.IgnorePatternWhitespace, true)]
        [TestCase(null, ".*", RegexOptions.None, false)]
        public void Matches(string? text, string pattern, RegexOptions options, bool passes) {
            var value = Given("A text", () => text);
            var regex = Given("A regular expression", () => new Regex(pattern, options));

            var result = When("It is checked that the whole text matches", () => value.Matches(regex));

            Then("The value passes only if it should", passes,
                    expected => Verify.That(result.IsSuccess.IsEqualTo(expected)));
        }

        [TestCase("ab12", "[0-9]+", RegexOptions.None, true)]
        [TestCase("ab12", "[A-Z]", RegexOptions.None, false)]
        [TestCase(null, ".*", RegexOptions.None, false)]
        public void ContainsMatchFor(string? text, string pattern, RegexOptions options, bool passes) {
            var value = Given("A text", () => text);
            var regex = Given("A regular expression", () => new Regex(pattern, options));

            var result = When("It is checked that a part of the text matches", () => value.ContainsMatchFor(regex));

            Then("The value passes only if it should", passes,
                    expected => Verify.That(result.IsSuccess.IsEqualTo(expected)));
        }
    }
}
