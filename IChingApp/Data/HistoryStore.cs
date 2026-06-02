using IChingApp.Models;
using System.Collections.Generic;

namespace IChingApp.Data
{
    public static class HistoryStore
    {
        private static readonly List<Reading> _readings = new List<Reading>();

        public static IReadOnlyList<Reading> All => _readings.AsReadOnly();

        public static int Count => _readings.Count;

        public static void Add(Reading reading)
        {
            _readings.Insert(0, reading);
        }

        public static void Clear()
        {
            _readings.Clear();
        }
    }
}