using TheDls.Server.Models;

namespace TheDls.Server.Models.Abstracts
{
    public abstract class Score : Entity
    {
        public DateTime TimeAchieved { get; set; }
        public bool Enjoyed { get; set; }
        public bool Beatable { get; set; }

        // User relationship
        public required string UserId { get; set; }
        public ApplicationUser? User { get; set; }
    }
}
