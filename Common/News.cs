namespace Common
{
    public class News
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public DateTime Date { get; set; }
        public string Src { get; set; }

        public News(string name, string description, DateTime date, string src)
        {
            Name = name;
            Description = description;
            Date = date;
            Src = src;
        }
    }
}
