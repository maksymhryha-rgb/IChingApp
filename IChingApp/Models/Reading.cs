using System;

namespace IChingApp.Models
{
    public class Reading
    {
        public int Id { get; set; }
        public string Question { get; set; }
        public Hexagram ResultHexagram { get; set; }
        public DateTime Date { get; set; }
        public string CoinResults { get; set; }
    }
}