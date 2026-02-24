using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;

namespace LPS.Core.Extensions
{
    public static class CollectionsExtensions
    {
        public static void Append(this object[] array, params object[] values)
        {
            foreach (var value in values)
            {
                var length = array.Length;

                Array.Resize(ref array, length + 1);

                array[length] = value;
            }
        }

        /// <summary>
        /// Clear a list, then add new items
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="source"></param>
        /// <param name="data">The data to place in the list</param>
        public static void ClearWith<T>(this List<T> source, List<T> data)
        {
            source ??= new List<T>();
            source.Clear();
            source.AddRange(data);
        }

        public static void ClearWith<T>(this List<T> source, IEnumerable<T> data) => ClearWith(source, data.ToList());

        public static void ClearWith<T1, T2>(this Dictionary<T1, T2> source, IEnumerable<KeyValuePair<T1, T2>> data)
        {
            if (source == null) return;

            source.Clear();

            foreach (var item in data) source.Add(item.Key, item.Value);
        }

        public static void ClearWith<T1, T2>(this ConcurrentDictionary<T1, T2> source, IEnumerable<KeyValuePair<T1, T2>> data)
        {
            if (source == null) throw new ArgumentNullException(nameof(source));
            if (data == null) throw new ArgumentNullException(nameof(data));

            source.Clear();

            foreach (var item in data) source.TryAdd(item.Key, item.Value);
        }

        public static void ClearWith<T>(this ConcurrentDictionary<int, T> source, List<T> items)
        {
            if (source == null) throw new ArgumentNullException(nameof(source));
            if (items == null) throw new ArgumentNullException(nameof(items));

            source.Clear();

            foreach (var item in items) source.TryAdd(items.IndexOf(item), item);
        }

        public static void ClearWith<T>(this ConcurrentDictionary<int, T> source, IEnumerable<T> items) => ClearWith(source, items.ToList());

        public static bool ContainsAll<TSource>(this IEnumerable<TSource> source, params TSource[] targets)
        {
            if (source == null || targets == null) return false;

            var normalizedSource = source.ToList();
            var normalizedTargets = targets.ToList();

            if (normalizedSource.Count < normalizedTargets.Count) return false;
            if (normalizedTargets.Count == 0) return true;

            return normalizedSource.All(normalizedSource.Contains);
        }

        public static bool ContainsAny<TSource>(this IEnumerable<TSource> source, IEnumerable<TSource> target)
        {
            return source.Any(target.Contains);
        }

        public static bool ContainsAny<TSource>(this IEnumerable<TSource> source, params TSource[] targets)
        {
            return ContainsAny(source, targets.ToList());
        }

        public static IEnumerable<TSource> DistinctOn<TSource, TKey>(this IEnumerable<TSource> source, Func<TSource, TKey> keySelector)
        {
            var seenKeys = new HashSet<TKey>();

            foreach (TSource element in source)
            {
                if (seenKeys.Add(keySelector(element)))
                {
                    yield return element;
                }
            }
        }

        /// <summary>
        /// Returns an enumerable of all items in the source array of a given type T
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="source"></param>
        /// <returns></returns>
        public static IEnumerable<T> GetAll<T>(this object[] source)
        {
            if (source == null || source.Length == 0) yield break;

            foreach (var item in source)
            {
                if (item is T result) yield return result;
            }
        }

        /// <summary>
        /// Returns the sole item from the enumerable or the default value if
        /// there are more than one or none. Does not throw.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="source"></param>
        /// <param name="predicate"></param>
        /// <returns></returns>
        public static T SoleOrDefault<T>(this IEnumerable<T> source, Expression<Func<T, bool>> predicate = null) => SoleOrDefault(source.AsQueryable(), predicate);

        /// <summary>
        /// Returns the sole item from the queryable or the default value if
        /// there are more than one or none. Does not throw.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="source"></param>
        /// <param name="predicate"></param>
        /// <returns></returns>
        public static T SoleOrDefault<T>(this IQueryable<T> source, Expression<Func<T, bool>> predicate = null)
        {
            if (source == null) return default;

            var filtered = (predicate == null ? source : source.Where(predicate)).ToArray();

            return filtered.Length == 1 ? filtered.First() : default;
        }

        public static string ToTagAttributesString(this Dictionary<string, string> source)
        {
            if (source == null) return null;
            if (!source.Any()) return string.Empty;

            return source.Select(attr => $" {attr.Key}{(string.IsNullOrWhiteSpace(attr.Value) ? "" : $"=\"{attr.Value}\"")}").Flatten().Trim();
        }

        public static IList<T> ToOrderedReadOnlyList<T>(this ConcurrentDictionary<int, T> source) => (source ?? new ConcurrentDictionary<int, T>()).OrderBy(kvp => kvp.Key).Select(kvp => kvp.Value).ToList().AsReadOnly();

        public static bool TryGetFirstOrDefault<T>(this IEnumerable<T> source, Func<T, bool> predicate, out T match)
        {
            match = source.FirstOrDefault(predicate);

            return match != null;
        }

        public static bool TryTakeLast<T>(this IEnumerable<T> collection, out T value) where T : class
        {
            value = collection?.LastOrDefault();

            return value != null;
        }

        public static List<T> WithRange<T>(this List<T> source, List<T> items)
        {
            if (source == null) return null;
            if (items == null) return source;

            source.AddRange(items);

            return source;
        }
    }
}
