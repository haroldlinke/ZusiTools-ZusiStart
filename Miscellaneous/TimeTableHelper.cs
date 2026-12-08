// TimeTableHelper.cs - Version: 8.8.6-osm.109 (2026-12-08) - ZusiKlassenLib 8.1.0 (NuGet) statt eigenem Ordner ZusiKlassenlib2
using Sovoma;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ZusiKlassenLib; // 8.8.6-osm.109
using ZusiKlassenLib.Common; // 8.8.6-osm.109
using ZusiKlassenLib.TimeTable; // 8.8.6-osm.109

namespace ZusiStart.Miscellaneous
{
    static class TimeTableHelper
    {
        public static string GetTitle(this TimeTable self)
        {
            ZusiDocumentBase doc = self.GetDocument();
            DataPathType dpt = DataPathType.Unknown;
            string s = Zusi.GetRelativePathOf(doc.Filename, ref dpt) + @"Timetables\";
            string[] ss = s.Split('\\');
            return string.Format("[{0}] {1}", ss[0], ss[1].Replace('_', '-'));
        }
    }
}
