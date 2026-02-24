using LPS.Core.Caching;
using System;
using System.Collections.Generic;

namespace LPS.Core.Interfaces
{
    public interface ICache
    {
        ICache Add<T>(CacheModule<T> item) where T : class;
        T Get<T>(string key) where T : class;
        T Get<T>() where T : class;
        List<T> GetAll<T>() where T : class;
        List<T> GetAll<T>(Func<CacheModule<T>, bool> predicate) where T : class;
        bool Has<T>(string key) where T : class;
        void Refresh<T>() where T : class;
        void Refresh<T>(string key) where T : class;
        void RefreshAll();
        void Remove<T>() where T : class;
        void Remove<T>(string key) where T : class;
        void Set<T>(T value) where T : class;
        void Set<T>(string key, T value) where T : class;
        bool TryAdd<T>(CacheModule<T> item, out Exception exception) where T : class;
        bool TryGet<T>(out T value) where T : class;
        bool TryGet<T>(string key, out T value) where T : class;
        bool TryGetAll<T>(out List<T> values) where T : class;
        bool TryGet<T>(Func<CacheModule<T>, bool> predicate, out List<T> values) where T : class;
        bool TrySet<T>(T value) where T : class;
    }
}
