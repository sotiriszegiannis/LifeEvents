using Domain;

namespace Repository.Helpers
{
    public class LifeEventTagFinancialBreakdownBuilder
    {
        public Dictionary<string, double> Build(
            LifeEventTagNode node,
            MoneyTransactionTypeEnum type)
        {
            var breakdown = new Dictionary<string, double>();

            foreach (var lifeEvent in node.LifeEvents)
            {
                var transaction = lifeEvent.MoneyTransaction;

                if (transaction == null || transaction.Type != type)
                    continue;

                var matchingChildren = node.Children
                    .Where(c => c.LifeEvents.Contains(lifeEvent))
                    .OrderBy(c => c.Tag.Id)
                    .ToList();

                var category = matchingChildren.Count == 0
                    ? "Uncategorized"
                    : string.Join(" - ", matchingChildren
                        .Select(c => c.Tag.Name));

                var amount = Math.Abs((double)transaction.Amount);

                if (amount == 0)
                    continue;

                if (!breakdown.ContainsKey(category))
                    breakdown[category] = 0;

                breakdown[category] += amount;
            }

            return breakdown;
        }
    }
}
