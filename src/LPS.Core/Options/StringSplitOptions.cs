using System;

namespace LPS.Core.Options
{
    [Flags]
    public enum StringSplitOptions
    {
        None = 0,
        RemoveEmptyEntries = 1,
        ConvertToLowerCase = 2,
        /// <summary>
        /// Use this to remove the trailing path from a stack of URIs
        /// </summary>
        RemoveTrailingForwardSlash = 4
    }
}
