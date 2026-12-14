namespace WebApp
{
    public class TagSummaryRDTO
    {
        public int Occurences { get; set; }
        public int Minutes { get; set; }
        public int Income { get; set; }
        public int Expenses { get; set; }
        public DateTime From { get; set; }
        public DateTime To { get; set; }
        public int TagId { get; set; }
    }
}
