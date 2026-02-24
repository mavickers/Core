using System.Diagnostics;

namespace LPS.Core.Extensions
{
    public static class AssemblyExtensions
    {
        public class CallerData
        {
            public string AssemblyName { get; set; }
            public string MemberName { get; set; }
            public string FilePath { get; set; }
            public int LineNumber { get; set; }
        }

        public static CallerData GetCallerData(int backFrame = 2)
        {
            var frame = new StackTrace()?.GetFrames()?[backFrame];
            var method = frame?.GetMethod();

            if (frame == null) return null;

            return new CallerData
            {
                AssemblyName = method?.DeclaringType?.Assembly?.GetName()?.Name ?? "N/A",
                MemberName = method?.Name ?? "N/A",
                FilePath = frame.GetFileName() ?? "N/A",
                LineNumber = frame.GetFileLineNumber()
            };
        }
    }
}
