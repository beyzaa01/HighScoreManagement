using HighScoreModels;
using System;
using System.Collections.Generic;
using System.Text;

namespace HighScoreDAL
{
    public interface IDAL
    {
        public FileType FileType { get; set; }
        public string FilePath { get; set; }
        List<Game> Games { get; }
        List<Player>Players { get; }
        List<HighScore>HighScores { get; }



        Task<int> Save();
        void Rollback();

    }
}
