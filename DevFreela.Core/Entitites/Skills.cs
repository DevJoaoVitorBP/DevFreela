namespace DevFreela.Core.Entitites
{
    public class Skills : BaseEntities
    {
        public Skills(string? description)
        {
            Description = description;
            CreatedAt = DateTime.Now;
        }

        public string? Description { get; private set; }
        public DateTime CreatedAt { get; private set; }
    }
}
