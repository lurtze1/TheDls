using TheDls.Server.Models.Abstracts;

namespace TheDls.Server.Models
{
    public class WordleScore : Score
    {
        public int Attempts { get; set; }
        public string? AttemptsGrid { get; set; }
    }
}
