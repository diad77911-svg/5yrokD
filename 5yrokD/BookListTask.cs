using System;

namespace BookListTask
{
   
    public class Book
    {
        public string Title { get; set; }
        public string Author { get; set; }
        public int Year { get; set; }

        public Book(string title, string author, int year)
        {
            Title = title ?? throw new ArgumentNullException(nameof(title));
            Author = author ?? throw new ArgumentNullException(nameof(author));
            Year = year;
        }

        public override string ToString()
        {
            return $"{Title} - {Author} ({Year})";
        }

        public override bool Equals(object obj)
        {
            if (obj is Book other)
                return Title == other.Title && Author == other.Author;
            return false;
        }

        public override int GetHashCode()
        {
            return (Title, Author).GetHashCode();
        }
    }
}