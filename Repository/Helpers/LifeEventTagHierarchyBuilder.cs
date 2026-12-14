namespace Repository.Helpers
{
    public class LifeEventTagHierarchyBuilder
    {
        public LifeEventTagNode Build(
            TagRDTO rootTag,
            List<LifeEventRDTO> lifeEvents)
        {
            var root = new LifeEventTagNode
            {
                Tag = rootTag,
                LifeEvents = lifeEvents
                    .Where(e => e.Tags?.Any(t => t.Id == rootTag.Id) == true)
                    .ToList()
            };

            var nodes = CreateNodes(root.LifeEvents, rootTag.Id);

            BuildChildren(root, nodes);

            return root;
        }

        public LifeEventTagNode Build(List<LifeEventRDTO> lifeEvents)
        {
            var root = new LifeEventTagNode
            {
                Tag = new TagRDTO
                {
                    Id = -1,
                    Name = "Monthly Financial Breakdown"
                },
                LifeEvents = lifeEvents
            };

            var nodes = CreateNodes(lifeEvents);

            BuildChildren(root, nodes, true);

            return root;
        }

        private List<LifeEventTagNode> CreateNodes(
            List<LifeEventRDTO> lifeEvents,
            int? excludedTagId = null)
        {
            return lifeEvents
                .SelectMany(e => e.Tags ?? new List<TagRDTO>())
                .Where(t => t.Id != excludedTagId)
                .DistinctBy(t => t.Id)
                .Select(t => new LifeEventTagNode
                {
                    Tag = t,
                    LifeEvents = lifeEvents
                        .Where(e => e.Tags?.Any(x => x.Id == t.Id) == true)
                        .ToList()
                })
                .ToList();
        }

        private void BuildChildren(
            LifeEventTagNode parent,
            List<LifeEventTagNode> nodes,
            bool isVirtualRoot = false)
        {
            var candidates = isVirtualRoot
                ? nodes
                : nodes
                    .Where(n => IsStrictSubset(n, parent))
                    .ToList();

            parent.Children = candidates
                .Where(candidate => !candidates.Any(other =>
                    IsStrictSubset(candidate, other)))
                .ToList();

            foreach (var child in parent.Children)
            {
                BuildChildren(child, candidates);
            }
        }

        private bool IsStrictSubset(
            LifeEventTagNode child,
            LifeEventTagNode parent)
        {
            return child.LifeEvents.Count < parent.LifeEvents.Count
                && child.LifeEvents.All(parent.LifeEvents.Contains);
        }
    }
}