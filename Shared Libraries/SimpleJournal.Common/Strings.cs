using System;

namespace SimpleJournal.Common
{
    public static class Strings
    {
        public const string Version = "0.7.3.0";
        public const string StoreVersion = "1.730.1.0";
        public const string Copyright = "Copyright © 2018-2026";

#if UWPNEW || NORMAL
        public static readonly DateTime ReleaseDate = new DateTime(2026, 12, 29, 21, 21, 0);
#else 
        public static readonly DateTime ReleaseDate = DateTime.Now;
#endif
    }
}