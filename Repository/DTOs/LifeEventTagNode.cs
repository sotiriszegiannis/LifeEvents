namespace Repository
{
    public class LifeEventTagNode
    {
        public TagRDTO Tag { get; set; }

        public List<LifeEventRDTO> LifeEvents { get; set; } = new();

        public List<LifeEventTagNode> Children { get; set; } = new();

        public bool HasChildren => Children.Count > 0;
    }
}
