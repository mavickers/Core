using LPS.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LPS.Core.Caching
{
    public class CacheModule<T> where T : class
    {
        private IDependencyResolver _dependencyResolver;

        private bool IsFactoried { get; set; }
        private bool IsFetched => RefreshId != Guid.Empty;
        private T InternalValue { get; set; }
        public bool IsSelfValued { get; set; }

        public Guid Id { get; } = Guid.NewGuid();
        public string CacheKey { get; set; }
        public IDependencyResolver DependencyResolver => _dependencyResolver;
        public int Expires { get; set; }
        public Func<T, IDependencyResolver, T> Refresher { get; set; }
        public Guid RefreshId { get; private set; } = Guid.Empty;
        public int Sliding { get; set; }

        public bool IsSliding { get; set; }
        public bool IsReady => !string.IsNullOrWhiteSpace(CacheKey);
        public List<CacheTags> Tags { get; set; }
        public Type Type { get; set; }

        public T Value
        {
            get
            {
                if (IsFetched) return InternalValue;
                if (!IsSelfValued && InternalValue != default(T)) return InternalValue;

                Refresh();

                return InternalValue;
            }
        }

        private CacheModule()
        {
            Tags = new List<CacheTags>();
            Type = typeof(T);
        }

        public CacheModule(T cacheKey) : this(typeof(T).FullName, cacheKey) { }

        public CacheModule(string cacheKey, T value = default) : this()
        {
            if (cacheKey == typeof(string).FullName) throw new ArgumentException("String values may not be initialized without both a cacheKey reference and string value");
            if (string.IsNullOrWhiteSpace(cacheKey)) throw new ArgumentException(nameof(cacheKey));

            IsSelfValued = typeof(T) == typeof(T).BaseType?.GetGenericArguments().ToList().FirstOrDefault();
            InternalValue = value ?? (IsSelfValued ? this as T : default);
            CacheKey = cacheKey;
        }

        public CacheModule<T> ClearTags()
        {
            Tags.Clear();

            return this;
        }

        public CacheModule<T> Refresh()
        {
            return Refresh(Guid.NewGuid());
        }

        public CacheModule<T> Refresh(Guid refreshId)
        {
            if (refreshId == RefreshId) return this;

            RefreshId = refreshId;

            if (Refresher != null) InternalValue = Refresher(InternalValue, _dependencyResolver);

            return this;
        }

        internal CacheModule<T> WithDependencyResolver(IDependencyResolver dependencyResolver)
        {
            _dependencyResolver = dependencyResolver;

            return this;
        }

        public CacheModule<T> WithRefresher(Action refreshDelegate)
        {
            Refresher = (val, _) =>
            {
                refreshDelegate();

                return val;
            };

            return this;
        }

        public CacheModule<T> WithRefresher(Func<T, T> refreshDelegate)
        {
            WithRefresher((currentValue, _) => refreshDelegate(currentValue));

            return this;
        }

        public CacheModule<T> WithRefresher(Func<T, IDependencyResolver, T> refreshDelegate)
        {
            Refresher = refreshDelegate;

            return this;
        }

        /// <summary>
        /// Marks the cache module as automatically refreshing when
        /// calling RefreshAll on the AppCache container.
        /// </summary>
        /// <returns></returns>
        public CacheModule<T> WithRefreshAll() => WithTag(CacheTags.RefreshAll);

        public CacheModule<T> WithTag(CacheTags tag)
        {
            Tags.Add(tag);

            return this;
        }
    }
}
