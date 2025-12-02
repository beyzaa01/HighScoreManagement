using System;
using System.Collections.Generic;
using System.Text;
using HighScoreDAL;
using HighScoreModels;

namespace HighScoreBL
{
    public class HighScoreManager
    {
        IDAL dAL;

        public HighScoreManager(FileType fileType)
        {
            dAL = fileType switch
            {
                FileType.json => new DALjson(),
                FileType.xml => new DALxml(),
                FileType.csv => new DALcsv(),
            };

        }
    }
}
