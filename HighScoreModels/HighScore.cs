using System;
using System.Collections.Generic;
using System.Text;

namespace HighScoreModels
{
    public class HighScore
    {
        public int PlayerID { get; set; }
        public int GameID { get; set; }
        public int Score { get; set; }
        public DateTime ScoreDate { get; set; } = DateTime.Now;
    }
}
