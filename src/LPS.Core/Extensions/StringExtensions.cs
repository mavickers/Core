using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;

namespace LPS.Core.Extensions
{
    public static class StringExtensions
    {
        public static readonly Regex CleanPattern = new Regex(@"[\'\'\-+!(){}\[\]^""`~*?:\\&| ]", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
        public static readonly Regex PlaceholderPattern = new Regex(@"\{\d+\}");
        public static readonly CaseInsensitiveComparerImpl CaseInsensitiveComparer = new();

        public static bool ContainsPattern(this string source, string[] patterns) => ContainsPattern(source, patterns.ToList());

        public static bool ContainsPattern(this string source, List<string> patterns)
        {
            if (string.IsNullOrWhiteSpace(source) || patterns == null || !patterns.Any()) return false;

            return patterns.Any(p => Regex.IsMatch(source, p));
        }

        public static string DefaultIfEmpty(this string source, string defaultValue)
        {
            return string.IsNullOrWhiteSpace(source) ? defaultValue : source;
        }

        public static bool EvalAsBool(this string source) => EvalAsBool(source, false);
        public static bool EvalAsBool(this string source, bool defaultValue) => bool.TryParse(source, out var result) ? result : defaultValue;
        public static T EvalAsEnum<T>(this string source) where T : struct, Enum => Enum.TryParse(source, true, out T result) ? result : default;
        public static int EvalAsInt(this string source, int defaultValue = default) => int.TryParse(source, out var result) ? result : defaultValue;

        public static HashSet<string> EvalAsCsvHashSet(this string source) => EvalAsCsvHashSet(source, new HashSet<string>());
        public static HashSet<string> EvalAsCsvHashSet(this string source, HashSet<string> defaultValue) => string.IsNullOrWhiteSpace(source) ? defaultValue : source.Split(',').Select(val => val.Trim()).ToHashSet();
        public static List<string> EvalAsCsvList(this string source) => EvalAsCsvList(source, new List<string>());
        public static List<string> EvalAsCsvList(this string source, List<string> defaultValue) => string.IsNullOrWhiteSpace(source) ? defaultValue : source.Split(',').Select(val => val.Trim()).ToList();
        public static HashSet<string> EvalAsRsvHashSet(this string source) => EvalAsRsvHashSet(source, new HashSet<string>());
        public static HashSet<string> EvalAsRsvHashSet(this string source, HashSet<string> defaultValue) => string.IsNullOrWhiteSpace(source) ? defaultValue : source.Split('\n').Select(val => val.ToLower().Trim()).Where(val => !string.IsNullOrWhiteSpace(val)).ToHashSet();
        public static List<string> EvalAsRsvList(this string source) => EvalAsRsvList(source, new List<string>());
        public static List<string> EvalAsRsvList(this string source, List<string> defaultValue) => string.IsNullOrWhiteSpace(source) ? defaultValue : source.Split('\n').Select(val => val.ToLower().Trim()).Where(val => !string.IsNullOrWhiteSpace(val)).ToList();

        public static bool EqualsCaseInsensitive(this string source, string other) => source != null && other != null && string.Equals(source, other, StringComparison.OrdinalIgnoreCase);

        public static bool EqualsCaseInsensitive(this string source, params string[] other)
        {
            if (string.IsNullOrWhiteSpace(source) || other == null || !other.Any()) return false;

            return other.Contains(source, CaseInsensitiveComparer);
        }

        public static string Flatten(this IEnumerable<string> source) => string.Join(string.Empty, source);
        public static string Flatten(this IEnumerable<string> source, string separator) => string.Join(separator, source);

        public static bool IsAnyNullOrWhiteSpace(params string[] values) => values.Any(string.IsNullOrWhiteSpace);

        public static bool IsWellFormedUri(this string source)
        {
            if (source == null) return false;

            var working = source.ToLower().Trim();

            return (working.StartsWith("http") && Uri.IsWellFormedUriString(working, UriKind.Absolute)) || Uri.IsWellFormedUriString(working, UriKind.Relative);
        }

        public static string LastChars(this string source, int length)
        {
            if (source == null) return null;
            if (source.Length < length) return source;

            return source.Substring(source.Length - length);
        }

        public static string NormalizedRedisConnectionString(this string source)
        {
            var normalizedCS = source;

            var password = source.Contains("@") ? $",password={normalizedCS.Split('@')[0]}" : string.Empty;
            var host = normalizedCS.Split('@')[source.Contains("@") ? 1 : 0];
            var query = host.Contains("?") ? host.Split('?')[1] : string.Empty;
            var hostName = host.Split('?')[0];
            var queryStrings = query.Split('&');
            var sslVal = queryStrings.FirstOrDefault(qs => qs.StartsWith("ssl", StringComparison.InvariantCultureIgnoreCase) && qs.Contains('='))?.Split('=')[1];
            var ssl = sslVal == null ? string.Empty : $",ssl={sslVal}";
            var dbVal = queryStrings.FirstOrDefault(qs => qs.StartsWith("db", StringComparison.InvariantCultureIgnoreCase) && qs.Contains('='))?.Split('=')[1];
            var db = dbVal == null ? string.Empty : $",defaultDatabase={dbVal}";

            normalizedCS = $"{hostName}{password}{ssl}{db}";

            return normalizedCS;
        }

        public static List<string> SplitOnCarriageReturn(this string source, Core.Options.StringSplitOptions options = Options.StringSplitOptions.RemoveEmptyEntries)
        {
            if (source == null) return new();

            var systemOptions = options == Options.StringSplitOptions.None ? System.StringSplitOptions.None : System.StringSplitOptions.RemoveEmptyEntries;
            var splits = source.Split(new string[] { "\n", "\r\n" }, systemOptions).ToList();

            if (options.HasFlag(Options.StringSplitOptions.ConvertToLowerCase)) splits = splits.Select(split => split.ToLower()).ToList();
            if (options.HasFlag(Options.StringSplitOptions.RemoveTrailingForwardSlash)) splits = splits.Select(split => split.TrimEnd('/')).ToList();

            return splits;
        }

        /// <summary>
        /// Splits a string given a delimiter and returns the last number of pieces
        /// denoted by the maxSplits parameter.
        /// </summary>
        /// <param name="source"></param>
        /// <param name="splitter"></param>
        /// <param name="maxSplits"></param>
        /// <returns></returns>
        public static string SplitLast(this string source, char splitter, int maxSplits)
        {
            if (source == null) return null;
            if (string.IsNullOrWhiteSpace(source) || maxSplits <= 1) return source;

            var splits = source.Split(splitter);

            if (splits.Length < maxSplits) return source;

            return string.Join($"{splitter}", splits.Skip(splits.Length - maxSplits));
        }

        /// <summary>
        /// Splits a string given a delimiter and returns an array of strings, with a maximum number
        /// of given splits. If the number of splits exceeds the maximum, the last element will be
        /// a concatenation of the remaining splits.
        /// </summary>
        /// <param name="source"></param>
        /// <param name="splitter"></param>
        /// <param name="maxSplits"></param>
        /// <returns></returns>
        public static string[] SplitMax(this string source, char splitter, int maxSplits)
        {
            if (source == null) return null;
            if (string.IsNullOrWhiteSpace(source) || maxSplits < 1) return new string[] { source };

            var splits = source.Split(splitter).ToList();
            var result = splits.Where(item => splits.IndexOf(item) < maxSplits).ToList();

            if (splits.Count > result.Count) result[maxSplits - 1] = $"{result[maxSplits - 1]},{string.Join(",", splits.Skip(result.Count))}";

            return result.ToArray();
        }

        public static bool StartsWith(this string source, string[] startStrings)
        {
            if (string.IsNullOrWhiteSpace(source) || startStrings == null || !startStrings.Any()) return false;

            var cleanedStrings = startStrings.Where(s => !string.IsNullOrWhiteSpace(s)).ToList();

            return cleanedStrings.Any(source.StartsWith);
        }

        public static bool StartsWithAny(this string source, IList<string> startStrings) => StartsWithAny(source, StringComparison.OrdinalIgnoreCase, startStrings);

        public static bool StartsWithAny(this string source, StringComparison comparisonType, IList<string> startStrings)
        {
            if (string.IsNullOrWhiteSpace(source) || startStrings == null || !startStrings.Any()) return false;

            var cleanedStrings = startStrings.Where(s => !string.IsNullOrWhiteSpace(s)).ToList();

            return cleanedStrings.Any(s => source.StartsWith(s, comparisonType));
        }

        public static bool StartsWithAny(this IList<string> startStrings, params string[] values) => StartsWithAny(startStrings, StringComparison.OrdinalIgnoreCase, values);

        public static bool StartsWithAny(this IList<string> startStrings, StringComparison comparisonType, params string[] values)
        {
            if (startStrings == null || startStrings.Count == 0 || values == null || values.Length == 0) return false;

            var cleanedStrings = startStrings.Where(s => !string.IsNullOrWhiteSpace(s)).ToList();
            var cleanedValues = values.Where(s => !string.IsNullOrWhiteSpace(s)).ToList();

            return cleanedStrings.Any(startString => cleanedValues.Any(startString.StartsWith));
        }

        public static string ToTelemetryDataPropertyName(this string input)
        {
            return $"[{Regex.Replace(input, "[^A-Za-z0-9-_]", "-")}]";
        }

        public static string Tokenize(this string input)
        {
            using var sha256 = SHA256.Create();
            var bytes = Encoding.UTF8.GetBytes(input);
            var hash = sha256.ComputeHash(bytes);

            return Convert.ToBase64String(hash);
        }

        public static string ToUrlSafe(this string input)
        {
            return Regex.Replace(input, "[^A-Za-z0-9-]", "-").ToLower();
        }

        public static string TrimStart(this string input, string trim)
        {
            if (string.IsNullOrWhiteSpace(input) || string.IsNullOrWhiteSpace(trim)) return input;
            if (input.StartsWith(trim)) return input.Substring(trim.Length);

            return input;
        }

        public static int TryParseIntOrDefault(this string source, int defaultValue) => string.IsNullOrWhiteSpace(source) ? 0 : int.TryParse(source, out var parsed) ? parsed : defaultValue;

        /// <summary>
        /// Attempts to return the requested piece of a split string given the input, splitter,
        /// and requested piece, returning whether or not the process was successful.
        /// </summary>
        /// <param name="input"></param>
        /// <param name="splitter"></param>
        /// <param name="piece"></param>
        /// <param name="result"></param>
        /// <returns></returns>
        public static bool TryGetSplitPiece(this string input, string splitter, int piece, out string result)
        {
            result = null;

            if (string.IsNullOrWhiteSpace(input)) return false;
            if (string.IsNullOrWhiteSpace(splitter)) return false;
            if (piece < 0) return false;

            var splits = input.Split(new[] { splitter }, System.StringSplitOptions.RemoveEmptyEntries);

            if (splits.Length < piece + 1) return false;

            result = splits[piece];

            return true;
        }

        public class CaseInsensitiveComparerImpl : IEqualityComparer<string>
        {
            public bool Equals(string x, string y)
            {
                if (x == null) return false;
                if (y == null) return false;

                return string.Equals(x, y, StringComparison.OrdinalIgnoreCase);
            }

            public int GetHashCode(string test) => test.GetHashCode();
        }
    }
}
