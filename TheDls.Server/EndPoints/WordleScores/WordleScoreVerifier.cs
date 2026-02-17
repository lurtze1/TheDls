namespace TheDls.Server.EndPoints.WordleScores
{
    public static class WordleScoreVerifier
    {
        public static bool VerifyWordleScore(string? attemptsGrid, int attempts, string wordOfTheDay)
        {
            if (attemptsGrid == null || attempts < 1 || attempts > 6 || string.IsNullOrEmpty(wordOfTheDay))
            {
                return false;
            }
            var rows = attemptsGrid.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
            if (rows.Length != attempts)
            {
                return false;
            }
            foreach (var row in rows)
            {
                if (row.Length != wordOfTheDay.Length)
                {
                    return false;
                }
                for (int i = 0; i < row.Length; i++)
                {
                    char cell = row[i];
                    char correctChar = wordOfTheDay[i];
                    if (cell != 'G' && cell != 'Y' && cell != 'B')
                    {
                        return false; // Invalid character
                    }
                    // Additional validation logic can be added here if needed
                }
            }
            return true;
        }
    }
}
