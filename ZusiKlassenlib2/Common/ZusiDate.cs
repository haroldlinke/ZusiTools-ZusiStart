// ZusiDate.cs - Version: 8.8.4-osm.46 (27.11.2026) - auch unvollstaendige Datumsangaben (yyyy-MM, yyyy) werden erkannt
using log4net;
using System;
using System.Globalization;

namespace ZusiKlassenLib2.Common
{
    public static class ZusiDate
    {
        private static readonly ILog Log = LogManager.GetLogger(typeof(ZusiDate));

        private static readonly string[] _formats = new string[]
        {
            LongDateFormat,
            ShortDateFormat,
            "yyyy-MM-dd HH:m:ss",
            "yyyy-MM", // 8.8.4-osm.46 nur Jahr und Monat (z.B. EinsatzAb="2009-01") -> 1. des Monats
            "yyyy"     // 8.8.4-osm.46 nur Jahr -> 1. Januar
        };

        private static readonly DateTimeStyles _defaultStyle =
            DateTimeStyles.AllowInnerWhite |
            DateTimeStyles.AllowLeadingWhite |
            DateTimeStyles.AllowTrailingWhite |
            DateTimeStyles.AllowWhiteSpaces |
            DateTimeStyles.AssumeLocal;

        public const string LongDateFormat = "yyyy-MM-dd HH:mm:ss";
        public const string ShortDateFormat = "yyyy-MM-dd";

        //---------------------------------------------------------------------
        public static DateTime? Parse(string dateString)
        {
            if (!string.IsNullOrEmpty(dateString))
            {
                if (DateTime.TryParseExact(dateString.Trim(), _formats, CultureInfo.InvariantCulture, _defaultStyle, out DateTime value))
                {
                    return value;
                }

                Log.ErrorFormat("Could not recognise '{0}' as a valid date.", dateString);
            }

            return null;
        }
    }
}
