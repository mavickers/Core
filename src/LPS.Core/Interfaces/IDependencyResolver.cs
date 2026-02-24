using LPS.Core.Models;
using LPS.Core.Options;
using System;

namespace LPS.Core.Interfaces
{
    public interface IDependencyResolver
    {
        public delegate void ParamsFactory(object context, IDependencyResolver resolver, object[] @params);

        Guid Id { get; }

        /// <summary>
        /// Add a parameter factory to the dependency resolver
        /// </summary>
        /// <param name="factory"></param>
        /// <remarks>
        /// A parameter factory enables custom modifications to the object[] passed into the Bind methods
        /// which take a Func(object[]) as a parameter
        /// </remarks>
        void AddParamsFactory(ParamsFactory factory);
        void Bind<T>(Func<T> method, DependencyScopes scope);
        void Bind<T>(Func<object[], T> method, DependencyScopes scope);
        void Bind<T>(Func<object[], T> method, DependencyScopes scope, string name);
        void Bind<T>(T value, DependencyScopes scope);
        void Bind<T>(T value, DependencyScopes scope, string name);
        void Bind<T1, T2>(DependencyScopes scope);
        void Bind<T1, T2>(DependencyScopes scope, string name);
        object Resolve(Type type);
        object[] Resolve(params Type[] types);
        T Resolve<T>();
        T Resolve<T>(string name);
        T Resolve<T>(object param);
        /// <summary>
        /// Resolve a dependency using one or more resolution tokens.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="tokens"></param>
        /// <returns></returns>
        T Resolve<T>(params ResolutionTokenModel[] tokens);

        bool TryResolve(Type type, out object value);
        bool TryResolve<T>(out T value);
        bool TryResolve<T>(out T value, string name);
        bool TryResolve<T>(out T value, object param);
        bool TryResolve<T>(out T value, params ResolutionTokenModel[] tokens);

        public class FailedResolutionException : Exception
        {
            public FailedResolutionException(string message) : base(message) { }
            public FailedResolutionException(string message, Exception innerException) : base(message, innerException) { }
        }
    }
}
