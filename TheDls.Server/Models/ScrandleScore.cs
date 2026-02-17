using Microsoft.EntityFrameworkCore;
using TheDls.Server.Models.Abstracts;

namespace TheDls.Server.Models
{
    public class ScrandleScore : Score
    {
        public int Score { get; set; }  // e.g., 7
        public string? ResultGrid { get; set; }  // e.g., "🟩🟩🟥🟩🟩🟩🟥🟥🟩🟩"
    }
}