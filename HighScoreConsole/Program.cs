using HighScoreModels;
using HighScoreBL;

// See https://aka.ms/new-console-template for more information
Console.WriteLine("Hello, World!");

FileType x = FileType.json;
HighScoreManager hSManager = new HighScoreManager(FileType.csv);