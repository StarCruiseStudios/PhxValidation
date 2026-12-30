// -----------------------------------------------------------------------------
//  <copyright file="Validations.cs" company="Star Cruise Studios LLC">
//      Copyright (c) 2022 Star Cruise Studios LLC. All rights reserved.
//      Licensed under the Apache License, Version 2.0.
//      See http://www.apache.org/licenses/LICENSE-2.0 for full license information.
//  </copyright>
// -----------------------------------------------------------------------------

namespace Phx.Validation {
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text.RegularExpressions;

    /// <summary> Contains extension methods used to validate constraints of values. </summary>
    public static class Validations {
        /// <summary> Validates that the given condition is <c> true </c>. </summary>
        /// <param name="condition"> The condition to validate. </param>
        /// <returns> The <see cref="ValidationResult" />. </returns>
        public static ValidationResult IsTrue(this bool condition) {
            return condition
                    ? ValidationResult.Success()
                    : ValidationResult.Failure("The expression was expected to be true.");
        }

        /// <summary> Validates that the given condition is <c> false </c>. </summary>
        /// <param name="condition"> The condition to validate. </param>
        /// <returns> The <see cref="ValidationResult" />. </returns>
        public static ValidationResult IsFalse(this bool condition) {
            return condition
                    ? ValidationResult.Failure("The expression was expected to be false.")
                    : ValidationResult.Success();
        }

        /// <summary> Validates that the given value is equal to the given expected value. </summary>
        /// <typeparam name="T"> The type of the value to validate. </typeparam>
        /// <param name="value"> The value to validate. </param>
        /// <param name="expected"> The expected value to validate against. </param>
        /// <returns> The <see cref="ValidationResult" />. </returns>
        public static ValidationResult IsEqualTo<T>(this T value, T expected) {
            return EqualityComparer<T>.Default.Equals(value, expected)
                    ? ValidationResult.Success()
                    : ValidationResult.Failure(
                            $"The value <{value}> did not match expected value <{expected}>."
                            + Differences.Describe(value, expected));
        }

        /// <summary> Validates that the given value is not equal to the given unexpected value. </summary>
        /// <typeparam name="T"> The type of the value to validate. </typeparam>
        /// <param name="value"> The value to validate. </param>
        /// <param name="unexpected"> The unexpected value to validate against. </param>
        /// <returns> The <see cref="ValidationResult" />. </returns>
        public static ValidationResult IsNotEqualTo<T>(this T value, T unexpected) {
            return EqualityComparer<T>.Default.Equals(value, unexpected)
                    ? ValidationResult.Failure($"The value <{value}> matched unexpected value <{unexpected}>.")
                    : ValidationResult.Success();
        }

        /// <summary> Validates that the given value references the given instance. </summary>
        /// <param name="value"> The value to validate. </param>
        /// <param name="expected"> The expected value to validate against. </param>
        /// <returns> The <see cref="ValidationResult" />. </returns>
        public static ValidationResult IsReferenceEqualTo(this object? value, object? expected) {
            return ReferenceEquals(value, expected)
                    ? ValidationResult.Success()
                    : ValidationResult.Failure(
                            $"The value <{value}> does not reference the expected object <{expected}>.");
        }

        /// <summary> Validates that the given value does not reference the given instance. </summary>
        /// <param name="value"> The value to validate. </param>
        /// <param name="unexpected"> The unexpected value to validate against. </param>
        /// <returns> The <see cref="ValidationResult" />. </returns>
        public static ValidationResult IsReferenceNotEqualTo(this object? value, object? unexpected) {
            return ReferenceEquals(value, unexpected)
                    ? ValidationResult.Failure(
                            $"The value <{value}> references unexpected object <{unexpected}>.")
                    : ValidationResult.Success();
        }

        /// <summary> Validates that the given value is <c> null </c>. </summary>
        /// <param name="value"> The value to validate. </param>
        /// <returns> The <see cref="ValidationResult" />. </returns>
        public static ValidationResult IsNull(this object? value) {
            return value == null
                    ? ValidationResult.Success()
                    : ValidationResult.Failure($"The value <{value}> is not null.");
        }

        /// <summary> Validates that the given value is not <c> null </c>. </summary>
        /// <param name="value"> The value to validate. </param>
        /// <returns> The <see cref="ValidationResult" />. </returns>
        public static ValidationResult IsNotNull(this object? value) {
            return value == null
                    ? ValidationResult.Failure("The value is null.")
                    : ValidationResult.Success();
        }

        /// <summary> Validates that the given string value is <c> null </c> or empty. </summary>
        /// <param name="value"> The value to validate. </param>
        /// <returns> The <see cref="ValidationResult" />. </returns>
        public static ValidationResult IsNullOrEmpty(this string? value) {
            return string.IsNullOrEmpty(value)
                    ? ValidationResult.Success()
                    : ValidationResult.Failure($"The value <{value}> is not null or empty.");
        }

        /// <summary> Validates that the given string value is not <c> null </c> or empty. </summary>
        /// <param name="value"> The value to validate. </param>
        /// <returns> The <see cref="ValidationResult" />. </returns>
        public static ValidationResult IsNotNullOrEmpty(this string? value) {
            return string.IsNullOrEmpty(value)
                    ? ValidationResult.Failure($"The value <{value}> is null or empty.")
                    : ValidationResult.Success();
        }

        /// <summary> Validates that the given string value is <c> null </c>, empty or entirely whitespace. </summary>
        /// <param name="value"> The value to validate. </param>
        /// <returns> The <see cref="ValidationResult" />. </returns>
        public static ValidationResult IsBlank(this string? value) {
            return string.IsNullOrWhiteSpace(value)
                    ? ValidationResult.Success()
                    : ValidationResult.Failure($"The value <{value}> is not blank.");
        }

        /// <summary> Validates that the given string value is not <c> null </c>, empty or entirely whitespace. </summary>
        /// <param name="value"> The value to validate. </param>
        /// <returns> The <see cref="ValidationResult" />. </returns>
        public static ValidationResult IsNotBlank(this string? value) {
            return string.IsNullOrWhiteSpace(value)
                    ? ValidationResult.Failure($"The value <{value}> is blank.")
                    : ValidationResult.Success();
        }

        /// <summary> Validates that the given collection is empty. </summary>
        /// <param name="collection"> The collection to validate. </param>
        /// <returns> The <see cref="ValidationResult" />. </returns>
        public static ValidationResult IsEmpty(this ICollection collection) {
            var count = collection.Count;
            return count == 0
                    ? ValidationResult.Success()
                    : ValidationResult.Failure($"The collection (size:{count}) is not empty.");
        }

        /// <summary> Validates that the given collection is not empty. </summary>
        /// <param name="collection"> The collection to validate. </param>
        /// <returns> The <see cref="ValidationResult" />. </returns>
        public static ValidationResult IsNotEmpty(this ICollection collection) {
            return collection.Count == 0
                    ? ValidationResult.Failure("The collection is empty.")
                    : ValidationResult.Success();
        }

        /// <summary> Validates that the given collection contains the given elements. </summary>
        /// <typeparam name="T"> The type of elements contained in the collection. </typeparam>
        /// <param name="collection"> The collection to validate. </param>
        /// <param name="elements"> The elements to search for. </param>
        /// <returns> The <see cref="ValidationResult" />. </returns>
        public static ValidationResult ContainsAll<T>(this IEnumerable<T> collection, params T[] elements) {
            return ContainsAll(collection, elements.AsEnumerable());
        }

        /// <summary> Validates that the given collection contains the given elements. </summary>
        /// <typeparam name="T"> The type of elements contained in the collection. </typeparam>
        /// <param name="collection"> The collection to validate. </param>
        /// <param name="elements"> The elements to search for. </param>
        /// <returns> The <see cref="ValidationResult" />. </returns>
        public static ValidationResult ContainsAll<T>(this IEnumerable<T> collection, IEnumerable<T> elements) {
            var searchElements = new HashSet<T>(elements);
            foreach (var value in collection) {
                _ = searchElements.Remove(value);

                if (searchElements.Count == 0) {
                    return ValidationResult.Success();
                }
            }

            return ValidationResult.Failure(
                    $"The collection did not contain elements: [{string.Join(" ", searchElements)}]");
        }

        /// <summary> Validates that the given collection contains at least one of the given elements. </summary>
        /// <typeparam name="T"> The type of elements contained in the collection. </typeparam>
        /// <param name="collection"> The collection to validate. </param>
        /// <param name="elements"> The elements to search for. </param>
        /// <returns> The <see cref="ValidationResult" />. </returns>
        public static ValidationResult ContainsAny<T>(this IEnumerable<T> collection, params T[] elements) {
            return ContainsAny(collection, elements.AsEnumerable());
        }

        /// <summary> Validates that the given collection contains at least one of the given elements. </summary>
        /// <typeparam name="T"> The type of elements contained in the collection. </typeparam>
        /// <param name="collection"> The collection to validate. </param>
        /// <param name="elements"> The elements to search for. </param>
        /// <returns> The <see cref="ValidationResult" />. </returns>
        public static ValidationResult ContainsAny<T>(this IEnumerable<T> collection, IEnumerable<T> elements) {
            var collectionToSearch = new HashSet<T>(collection);
            foreach (var searchValue in elements) {
                if (collectionToSearch.Contains(searchValue)) {
                    return ValidationResult.Success();
                }
            }

            return ValidationResult.Failure("The collection did not contain any of the provided elements.");
        }

        /// <summary> Validates that the given string value contains the given text. </summary>
        /// <param name="value"> The value to validate. A value of <c> null </c> never passes. </param>
        /// <param name="substring"> The text to search for. </param>
        /// <returns> The <see cref="ValidationResult" />. </returns>
        public static ValidationResult ContainsSubstring(this string? value, string substring) {
            return value != null && value.IndexOf(substring, StringComparison.Ordinal) >= 0
                    ? ValidationResult.Success()
                    : ValidationResult.Failure(
                            $"The value <{value}> does not contain <{substring}>.");
        }

        /// <summary> Validates that the given string value contains the given text, ignoring case. </summary>
        /// <param name="value"> The value to validate. A value of <c> null </c> never passes. </param>
        /// <param name="substring"> The text to search for. </param>
        /// <returns> The <see cref="ValidationResult" />. </returns>
        public static ValidationResult ContainsCaseInsensitiveSubstring(this string? value, string substring) {
            return value != null && value.IndexOf(substring, StringComparison.OrdinalIgnoreCase) >= 0
                    ? ValidationResult.Success()
                    : ValidationResult.Failure(
                            $"The value <{value}> does not contain <{substring}>, ignoring case.");
        }

        /// <summary> Validates that the given string value starts with the given text. </summary>
        /// <param name="value"> The value to validate. A value of <c> null </c> never passes. </param>
        /// <param name="substring"> The text to search for. </param>
        /// <returns> The <see cref="ValidationResult" />. </returns>
        public static ValidationResult StartsWithSubstring(this string? value, string substring) {
            return value != null && value.StartsWith(substring, StringComparison.Ordinal)
                    ? ValidationResult.Success()
                    : ValidationResult.Failure(
                            $"The value <{value}> does not start with <{substring}>.");
        }

        /// <summary> Validates that the given string value starts with the given text, ignoring case. </summary>
        /// <param name="value"> The value to validate. A value of <c> null </c> never passes. </param>
        /// <param name="substring"> The text to search for. </param>
        /// <returns> The <see cref="ValidationResult" />. </returns>
        public static ValidationResult StartsWithCaseInsensitiveSubstring(this string? value, string substring) {
            return value != null && value.StartsWith(substring, StringComparison.OrdinalIgnoreCase)
                    ? ValidationResult.Success()
                    : ValidationResult.Failure(
                            $"The value <{value}> does not start with <{substring}>, ignoring case.");
        }

        /// <summary> Validates that the given string value ends with the given text. </summary>
        /// <param name="value"> The value to validate. A value of <c> null </c> never passes. </param>
        /// <param name="substring"> The text to search for. </param>
        /// <returns> The <see cref="ValidationResult" />. </returns>
        public static ValidationResult EndsWithSubstring(this string? value, string substring) {
            return value != null && value.EndsWith(substring, StringComparison.Ordinal)
                    ? ValidationResult.Success()
                    : ValidationResult.Failure(
                            $"The value <{value}> does not end with <{substring}>.");
        }

        /// <summary> Validates that the given string value ends with the given text, ignoring case. </summary>
        /// <param name="value"> The value to validate. A value of <c> null </c> never passes. </param>
        /// <param name="substring"> The text to search for. </param>
        /// <returns> The <see cref="ValidationResult" />. </returns>
        public static ValidationResult EndsWithCaseInsensitiveSubstring(this string? value, string substring) {
            return value != null && value.EndsWith(substring, StringComparison.OrdinalIgnoreCase)
                    ? ValidationResult.Success()
                    : ValidationResult.Failure(
                            $"The value <{value}> does not end with <{substring}>, ignoring case.");
        }

        /// <summary> Validates that the entire given string value matches the given regular expression. </summary>
        /// <param name="value"> The value to validate. A value of <c> null </c> never passes. </param>
        /// <param name="regex"> The regular expression to match. </param>
        /// <returns> The <see cref="ValidationResult" />. </returns>
        public static ValidationResult Matches(this string? value, Regex regex) {
            return value != null && MatchesEntirely(value, regex)
                    ? ValidationResult.Success()
                    : ValidationResult.Failure(
                            $"The value <{value}> does not match the regular expression <{regex}>.");
        }

        /// <summary> Validates that the given string value contains a match for the given regular expression. </summary>
        /// <param name="value"> The value to validate. A value of <c> null </c> never passes. </param>
        /// <param name="regex"> The regular expression to search for. </param>
        /// <returns> The <see cref="ValidationResult" />. </returns>
        public static ValidationResult ContainsMatchFor(this string? value, Regex regex) {
            return value != null && regex.IsMatch(value)
                    ? ValidationResult.Success()
                    : ValidationResult.Failure(
                            $"The value <{value}> does not contain a match for the regular expression <{regex}>.");
        }

        /// <summary> Validates that the given collection contains exactly the given number of elements. </summary>
        /// <typeparam name="T"> The type of elements contained in the collection. </typeparam>
        /// <param name="collection"> The collection to validate. </param>
        /// <param name="expectedSize"> The number of elements to validate against. </param>
        /// <returns> The <see cref="ValidationResult" />. </returns>
        public static ValidationResult HasSizeOf<T>(this IEnumerable<T> collection, int expectedSize) {
            var size = collection.Count();
            return size == expectedSize
                    ? ValidationResult.Success()
                    : ValidationResult.Failure(
                            $"The collection (size:{size}) does not contain exactly {expectedSize} elements.");
        }

        /// <summary> Validates that the given collection contains at least the given number of elements. </summary>
        /// <typeparam name="T"> The type of elements contained in the collection. </typeparam>
        /// <param name="collection"> The collection to validate. </param>
        /// <param name="expectedSize"> The number of elements to validate against. </param>
        /// <returns> The <see cref="ValidationResult" />. </returns>
        public static ValidationResult HasSizeOfAtLeast<T>(this IEnumerable<T> collection, int expectedSize) {
            var size = collection.Count();
            return size >= expectedSize
                    ? ValidationResult.Success()
                    : ValidationResult.Failure(
                            $"The collection (size:{size}) does not contain at least {expectedSize} elements.");
        }

        /// <summary> Validates that the given collection contains at most the given number of elements. </summary>
        /// <typeparam name="T"> The type of elements contained in the collection. </typeparam>
        /// <param name="collection"> The collection to validate. </param>
        /// <param name="expectedSize"> The number of elements to validate against. </param>
        /// <returns> The <see cref="ValidationResult" />. </returns>
        public static ValidationResult HasSizeOfAtMost<T>(this IEnumerable<T> collection, int expectedSize) {
            var size = collection.Count();
            return size <= expectedSize
                    ? ValidationResult.Success()
                    : ValidationResult.Failure(
                            $"The collection (size:{size}) does not contain at most {expectedSize} elements.");
        }

        /// <summary> Validates that the given string value is part of the given text. </summary>
        /// <param name="value"> The value to validate. </param>
        /// <param name="text"> The text to search in. </param>
        /// <returns> The <see cref="ValidationResult" />. </returns>
        public static ValidationResult IsIn(this string value, string text) {
            return text.IndexOf(value, StringComparison.Ordinal) >= 0
                    ? ValidationResult.Success()
                    : ValidationResult.Failure(
                            $"The value <{value}> is not in the text <{text}>.");
        }

        /// <summary> Validates that the given value is an element of the given collection. </summary>
        /// <typeparam name="T"> The type of the value to validate. </typeparam>
        /// <param name="value"> The value to validate. </param>
        /// <param name="collection"> The collection to search in. </param>
        /// <returns> The <see cref="ValidationResult" />. </returns>
        public static ValidationResult IsIn<T>(this T value, IEnumerable<T> collection) {
            var elements = collection as ICollection<T> ?? collection.ToList();
            return elements.Contains(value)
                    ? ValidationResult.Success()
                    : ValidationResult.Failure(
                            $"The value <{value}> is not in the collection [{string.Join(" ", elements)}].");
        }

        /// <summary> Validates that the given value is a key of the given dictionary. </summary>
        /// <typeparam name="TKey"> The type of the value to validate. </typeparam>
        /// <typeparam name="TValue"> The type of the values of the dictionary. </typeparam>
        /// <param name="value"> The value to validate. </param>
        /// <param name="dictionary"> The dictionary to search in. </param>
        /// <returns> The <see cref="ValidationResult" />. </returns>
        public static ValidationResult IsIn<TKey, TValue>(
                this TKey value,
                IReadOnlyDictionary<TKey, TValue> dictionary
        ) {
            return dictionary.ContainsKey(value)
                    ? ValidationResult.Success()
                    : ValidationResult.Failure(
                            $"The value <{value}> is not in the keys [{string.Join(" ", dictionary.Keys)}] of the dictionary.");
        }

        /// <summary> Validates that the given string value is not part of the given text. </summary>
        /// <param name="value"> The value to validate. </param>
        /// <param name="text"> The text to search in. </param>
        /// <returns> The <see cref="ValidationResult" />. </returns>
        public static ValidationResult IsNotIn(this string value, string text) {
            return text.IndexOf(value, StringComparison.Ordinal) < 0
                    ? ValidationResult.Success()
                    : ValidationResult.Failure(
                            $"The value <{value}> is in the text <{text}>.");
        }

        /// <summary> Validates that the given value is not an element of the given collection. </summary>
        /// <typeparam name="T"> The type of the value to validate. </typeparam>
        /// <param name="value"> The value to validate. </param>
        /// <param name="collection"> The collection to search in. </param>
        /// <returns> The <see cref="ValidationResult" />. </returns>
        public static ValidationResult IsNotIn<T>(this T value, IEnumerable<T> collection) {
            var elements = collection as ICollection<T> ?? collection.ToList();
            return !elements.Contains(value)
                    ? ValidationResult.Success()
                    : ValidationResult.Failure(
                            $"The value <{value}> is in the collection [{string.Join(" ", elements)}].");
        }

        /// <summary> Validates that the given value is not a key of the given dictionary. </summary>
        /// <typeparam name="TKey"> The type of the value to validate. </typeparam>
        /// <typeparam name="TValue"> The type of the values of the dictionary. </typeparam>
        /// <param name="value"> The value to validate. </param>
        /// <param name="dictionary"> The dictionary to search in. </param>
        /// <returns> The <see cref="ValidationResult" />. </returns>
        public static ValidationResult IsNotIn<TKey, TValue>(
                this TKey value,
                IReadOnlyDictionary<TKey, TValue> dictionary
        ) {
            return !dictionary.ContainsKey(value)
                    ? ValidationResult.Success()
                    : ValidationResult.Failure(
                            $"The value <{value}> is in the keys [{string.Join(" ", dictionary.Keys)}] of the dictionary.");
        }

        /// <summary> Validates that the given value is not 0. </summary>
        /// <param name="value"> The value to validate. </param>
        /// <returns> The <see cref="ValidationResult" />. </returns>
        public static ValidationResult IsNotZero(this int value) {
            return value == 0
                    ? ValidationResult.Failure("The value is 0.")
                    : ValidationResult.Success();
        }

        /// <summary> Validates that the given value is within the given range. </summary>
        /// <typeparam name="T"> The type of the value to validate. </typeparam>
        /// <param name="value"> The value to validate. </param>
        /// <param name="min">
        ///     The minimum value of the range. <paramref name="min" /> is inclusive by default, use the
        ///     <see cref="minInclusive" /> parameter to change this.
        /// </param>
        /// <param name="max">
        ///     The maximum value of the range. <paramref name="max" /> is inclusive by default, use the
        ///     <see cref="maxInclusive" /> parameter to change this.
        /// </param>
        /// <param name="minInclusive"> A value indicating whether <paramref name="min" /> is inclusive. </param>
        /// <param name="maxInclusive"> A value indicating whether <paramref name="max" /> is inclusive. </param>
        /// <returns> The <see cref="ValidationResult" />. </returns>
        public static ValidationResult IsInRange<T>(
                this T value,
                T min,
                T max,
                bool minInclusive = true,
                bool maxInclusive = true
        ) where T : IComparable<T> {
            var minComparison = value.CompareTo(min);
            if (minComparison < 0 || (!minInclusive && minComparison == 0)) {
                return ValidationResult.Failure(
                        $"The value {value} is outside of the range {(minInclusive ? "[" : "(")}{min}, {max}{(maxInclusive ? "]" : ")")}");
            }

            var maxComparison = value.CompareTo(max);
            if (maxComparison > 0 || (!maxInclusive && maxComparison == 0)) {
                return ValidationResult.Failure(
                        $"The value {value} is outside of the range {(minInclusive ? "[" : "(")}{min}, {max}{(maxInclusive ? "]" : ")")}");
            }

            return ValidationResult.Success();
        }

        /// <summary>
        /// Validates that a given value is less than another value. 
        /// </summary>
        /// <param name="value">The value to validate.</param>
        /// <param name="other">The value to compare to.</param>
        /// <typeparam name="T">The type of the value to validate. </typeparam>
        /// <returns>The <see cref="ValidationResult" />. </returns>
        public static ValidationResult IsLessThan<T>(this T value, T other) where T : IComparable<T> {
            return value.CompareTo(other) < 0
                    ? ValidationResult.Success()
                    : ValidationResult.Failure($"The value {value} is greater than or equal to {other}.");
        }

        /// <summary>
        /// Validates that a given value is less than or equal to another value. 
        /// </summary>
        /// <param name="value">The value to validate.</param>
        /// <param name="other">The value to compare to.</param>
        /// <typeparam name="T">The type of the value to validate. </typeparam>
        /// <returns>The <see cref="ValidationResult" />. </returns>
        public static ValidationResult IsLessThanOrEqualTo<T>(this T value, T other) where T : IComparable<T> {
            return value.CompareTo(other) <= 0
                    ? ValidationResult.Success()
                    : ValidationResult.Failure($"The value {value} is greater than {other}.");
        }

        /// <summary>
        /// Validates that a given value is greater than another value. 
        /// </summary>
        /// <param name="value">The value to validate.</param>
        /// <param name="other">The value to compare to.</param>
        /// <typeparam name="T">The type of the value to validate. </typeparam>
        /// <returns>The <see cref="ValidationResult" />. </returns>
        public static ValidationResult IsGreaterThan<T>(this T value, T other) where T : IComparable<T> {
            return value.CompareTo(other) > 0
                    ? ValidationResult.Success()
                    : ValidationResult.Failure($"The value {value} is less than or equal to {other}.");
        }

        /// <summary>
        /// Validates that a given value is greater than or equal to another value. 
        /// </summary>
        /// <param name="value">The value to validate.</param>
        /// <param name="other">The value to compare to.</param>
        /// <typeparam name="T">The type of the value to validate. </typeparam>
        /// <returns>The <see cref="ValidationResult" />. </returns>
        public static ValidationResult IsGreaterThanOrEqualTo<T>(this T value, T other) where T : IComparable<T> {
            return value.CompareTo(other) >= 0
                    ? ValidationResult.Success()
                    : ValidationResult.Failure($"The value {value} is less than {other}.");
        }

        /// <summary> Validates that the given value is assignable to the given type. </summary>
        /// <typeparam name="T"> The type to validate against. </typeparam>
        /// <param name="value"> The value to validate. </param>
        /// <returns> The <see cref="ValidationResult" />. </returns>
        public static ValidationResult IsType<T>(this object? value) {
            return value is T
                    ? ValidationResult.Success()
                    : ValidationResult.Failure($"The value <{value}> is not assignable to type <{typeof(T)}>.");
        }

        /// <summary> Validates that the given value is assignable to the given type or is <c> null </c>. </summary>
        /// <typeparam name="T"> The type to validate against. </typeparam>
        /// <param name="value"> The value to validate. </param>
        /// <returns> The <see cref="ValidationResult" />. </returns>
        public static ValidationResult IsTypeOrNull<T>(this object? value) {
            return value is null or T
                    ? ValidationResult.Success()
                    : ValidationResult.Failure(
                            $"The value <{value}> is not null and not assignable to type <{typeof(T)}>.");
        }

        private static bool MatchesEntirely(string value, Regex regex) {
            // A match that happens to cover the value is not enough, as "a|ab" finds only "a" in "ab". The line break
            // ends a comment at the end of the expression, and is ignored itself.
            var end = regex.Options.HasFlag(RegexOptions.IgnorePatternWhitespace)
                    ? "\n"
                    : string.Empty;
            return Regex.IsMatch(
                    value,
                    $@"\A(?:{regex}{end})\z",
                    regex.Options & ~RegexOptions.Compiled,
                    regex.MatchTimeout);
        }
    }
}
