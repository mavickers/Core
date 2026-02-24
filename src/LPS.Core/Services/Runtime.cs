using System;
using System.Reflection;

namespace LPS.Core.Services
{
    /// <summary>
    /// Returns various system runtime values
    /// </summary>
    public static class Runtime
    {
        public static string AssemblyVersion { get; } = Assembly.GetExecutingAssembly().GetName().Version.ToString();
        public static string CacheBuster { get; } = $"{AssemblyVersion.Replace('.', '-')}-{DateTime.UtcNow:yyyyMMdd-HHmmss-UTC}";
    }
}
