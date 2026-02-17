namespace TheDls.Server.Models.Abstracts
{
    public abstract class Entity
    {
        public Guid Id { get; set; } = Guid.NewGuid();
    }
}
