using HighScoreModels;
using System;
using System.Collections.Generic;
using System.Text;

namespace HighScoreDAL
{
    public class DALjson : DALBase
    {
        public override Task<int> Save()
        {
            throw new NotImplementedException();
        }

        protected override List<Game> LoadGames()
        {
            throw new NotImplementedException();
        }

        protected override List<HighScore> LoadHighScores()
        {
            throw new NotImplementedException();
        }

        protected override List<Player> LoadPlayers()
        {
            throw new NotImplementedException();
        }
    }
}
