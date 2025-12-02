using System;
using System.Collections.Generic;
using System.Text;

namespace HighScoreModels
{
    public class Player
    {
        public int PlayerID { get; set; }
        public string GamerTag { get; set; } = string.Empty;
        public DateTime EntryDate { get; set; } = DateTime.Now;
        public DateTime? ExitDate { get; set; }
    }
}
