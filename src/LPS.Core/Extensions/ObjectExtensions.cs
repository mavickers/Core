using System;
using System.Collections.Generic;
using System.Linq;

namespace LPS.Core.Extensions
{
    public static class ObjectExtensions
    {
        public static List<T> Get<T>(this object[] parameters)
        {
            var result = new List<T>();

            foreach (var parameter in parameters)
            {
                if (parameter == null) continue;

                var type = parameter.GetType();

                if (parameter is not T && type != typeof(T) && type.BaseType != typeof(T)) continue;

                result.Add((T)parameter);
            }

            return result;
        }

        public static T GetFirst<T>(this object[] parameters)
        {
            foreach (var parameter in parameters)
            {
                if (parameter == null) continue;
                if (parameter is T) return (T)parameter;

                var type = parameter.GetType();

                if (type == typeof(T)) return (T)parameter;
                if (type.BaseType == typeof(T)) return (T)parameter;
            }

            return default(T);
        }

        public static List<Type> GetImplementations<T>(this object[] parameters)
        {
            var result = new List<Type>();
            var types = parameters.Get<Type>();

            if (!types?.Any() ?? true) return result;

            var interfaceType = typeof(T);

            foreach (var type in types)
            {
                if (type == null) continue;
                if (interfaceType.IsAssignableFrom(type)) result.Add(type);
            }

            return result;
        }

        public static bool Has<T>(this object[] parameters) => parameters.TryGetFirst<T>(out _);

        public static string TypeKey(Type type) => type == null ? null : $"{type.FullName}, {type.Assembly.FullName}";

        public static bool TryGetFirst<T>(this object[] parameters, out T value)
        {
            value = GetFirst<T>(parameters);

            return value != null;
        }

        public static object[] With(this object[] parameters, params object[] values)
        {
            var result = new List<object>(parameters);

            result.AddRange(values);

            return result.ToArray();
        }
    }
}
