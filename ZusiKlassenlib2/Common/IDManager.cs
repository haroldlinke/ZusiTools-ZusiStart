// IDManager.cs - Version: 8.8.4-osm.55 (2026-11-27) - GetNextID threadsicher (paralleles Laden erzeugte doppelte IDs)
using System.IO;
using System.Text;

namespace ZusiKlassenLib2.Common
{
    public static class IDManager
    {
        private static ulong _id = 0;

        public static ulong GetNextID()
        {
            //return ++_id; // 8.8.4-osm.55 nicht threadsicher: seit dem parallelen Laden (osm.43) bekamen Zuege doppelte IDs
            return System.Threading.Interlocked.Increment(ref _id); // 8.8.4-osm.55
        }

        public static void ReadID(Stream s)
        {
            BinaryReader br = new(s, Encoding.Default, true);
            _id = br.ReadUInt64();
        }

        public static void WriteID(Stream s)
        {
            BinaryWriter bw = new(s, Encoding.Default, true);
            bw.Write(_id);
        }
    }
}
