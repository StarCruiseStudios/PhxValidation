// -----------------------------------------------------------------------------
//  <copyright file="CollectionValidationsTest.cs" company="Star Cruise Studios LLC">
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
    public class CollectionValidationsTest : LoggingTestClass {
        [TestCase(2, 3, false)]
        [TestCase(3, 3, true)]
        [TestCase(4, 3, false)]
        public void HasSizeOf(int size, int expectedSize, bool passes) {
            var collection = Given("A collection with some elements", () => Enumerable.Range(0, size));

            var result = When("It is checked that it has exactly the expected size", () => collection.HasSizeOf(expectedSize));

            Then("The value passes only if it should", passes,
                    expected => Verify.That(result.IsSuccess.IsEqualTo(expected)));
        }

        [TestCase(2, 3, false)]
        [TestCase(3, 3, true)]
        [TestCase(4, 3, true)]
        public void HasSizeOfAtLeast(int size, int expectedSize, bool passes) {
            var collection = Given("A collection with some elements", () => Enumerable.Range(0, size));

            var result = When("It is checked that it has at least the expected size", () => collection.HasSizeOfAtLeast(expectedSize));

            Then("The value passes only if it should", passes,
                    expected => Verify.That(result.IsSuccess.IsEqualTo(expected)));
        }

        [TestCase(2, 3, true)]
        [TestCase(3, 3, true)]
        [TestCase(4, 3, false)]
        public void HasSizeOfAtMost(int size, int expectedSize, bool passes) {
            var collection = Given("A collection with some elements", () => Enumerable.Range(0, size));

            var result = When("It is checked that it has at most the expected size", () => collection.HasSizeOfAtMost(expectedSize));

            Then("The value passes only if it should", passes,
                    expected => Verify.That(result.IsSuccess.IsEqualTo(expected)));
        }

        [TestCase("ell", true)]
        [TestCase("ELL", false)]
        public void IsInText(string search, bool passes) {
            var value = Given("A text", () => search);
            var text = Given("A longer text", () => "Hello");

            var result = When("It is checked that the first is in the second", () => value.IsIn(text));

            Then("The value passes only if it should", passes,
                    expected => Verify.That(result.IsSuccess.IsEqualTo(expected)));
        }

        [TestCase(2, true)]
        [TestCase(4, false)]
        public void IsInCollection(int search, bool passes) {
            var value = Given("A number", () => search);
            var collection = Given("A list of numbers", () => new List<int> { 1, 2, 3 });

            var result = When("It is checked that the number is in the list", () => value.IsIn(collection));

            Then("The value passes only if it should", passes,
                    expected => Verify.That(result.IsSuccess.IsEqualTo(expected)));
        }

        [TestCase("one", true)]
        [TestCase("two", false)]
        public void IsInDictionary(string search, bool passes) {
            var value = Given("A text", () => search);
            var dictionary = Given("A dictionary", () => new Dictionary<string, int> { ["one"] = 1 });

            var result = When("It is checked that the text is a key of the dictionary", () => value.IsIn(dictionary));

            Then("The value passes only if it should", passes,
                    expected => Verify.That(result.IsSuccess.IsEqualTo(expected)));
        }

        [TestCase("ell", false)]
        [TestCase("ELL", true)]
        public void IsNotInText(string search, bool passes) {
            var value = Given("A text", () => search);
            var text = Given("A longer text", () => "Hello");

            var result = When("It is checked that the first is not in the second", () => value.IsNotIn(text));

            Then("The value passes only if it should", passes,
                    expected => Verify.That(result.IsSuccess.IsEqualTo(expected)));
        }

        [TestCase(2, false)]
        [TestCase(4, true)]
        public void IsNotInCollection(int search, bool passes) {
            var value = Given("A number", () => search);
            var collection = Given("A list of numbers", () => new List<int> { 1, 2, 3 });

            var result = When("It is checked that the number is not in the list", () => value.IsNotIn(collection));

            Then("The value passes only if it should", passes,
                    expected => Verify.That(result.IsSuccess.IsEqualTo(expected)));
        }

        [TestCase("one", false)]
        [TestCase("two", true)]
        public void IsNotInDictionary(string search, bool passes) {
            var value = Given("A text", () => search);
            var dictionary = Given("A dictionary", () => new Dictionary<string, int> { ["one"] = 1 });

            var result = When("It is checked that the text is not a key of the dictionary", () => value.IsNotIn(dictionary));

            Then("The value passes only if it should", passes,
                    expected => Verify.That(result.IsSuccess.IsEqualTo(expected)));
        }
    }
}
