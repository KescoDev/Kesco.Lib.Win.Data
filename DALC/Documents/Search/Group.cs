namespace Kesco.Lib.Win.Data.DALC.Documents.Search
{
    public enum Groups
    {
        Document = 0,
        EForm = 1
    }

    public class Group
    {
        private string name;
        private SearchOption[] options;

        public Group(string name, SearchOption[] options)
        {
            this.name = name;
            this.options = options;
        }

        public string Name
        {
            get { return name; }
        }

        public SearchOption[] Options
        {
            get { return options; }
        }

    }
}