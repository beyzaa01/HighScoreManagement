using HighScoreModels;
using System;
using System.Collections.Generic;
using System.Text;

namespace HighScoreDAL
{
    public abstract class DALBase : IDAL
    {

        protected List<Game>? _games;
        protected List<Player>? _players;
        protected List<HighScore>? _highScores;
      
        public string FilePath { get; set; } = Environment.GetFolderPath
            (Environment.SpecialFolder.MyDocuments) + @"\HighScore";

        public FileType FileType { get; set; } = FileType.json;

        public List<Game> Games => _games ??= LoadGames();

        public List<Player> Players => _players ??= LoadPlayers();

        public List<HighScore> HighScores => _highScores ??= LoadHighScores();

        protected abstract List<Game> LoadGames();
        protected abstract List<Player> LoadPlayers();
        protected abstract List<HighScore> LoadHighScores();

        public void Rollback()
        {
            _games = null;
            _players = null;
            _highScores = null;
        }

        public abstract Task<int> Save();
    }
}
