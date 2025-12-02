namespace HighScoreModels
{
    public class Game
    {
        public int GameID { get; set; }
        public string Title { get; set; } = string.Empty;
        public DateTime ReleaseDate { get; set; }
        public string Publisher { get; set; } = string.Empty;
        public string Notes { get; set; } = string.Empty;
        
    }
}
