using System;

namespace SmartBookNavigator
{
    public class Book
    {
        public string Title { get; set; }
        public string Author { get; set; }
        public string Genre { get; set; }
        public double Rating { get; set; }
        public int AgeRestriction { get; set; } // Например: 0, 6, 12, 16, 18
        public string Description { get; set; }

        public string AgeLabel => $"{AgeRestriction}+";
    }
}
