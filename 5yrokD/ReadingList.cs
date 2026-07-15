using System;
using System.Collections.Generic;
using System.Linq;

namespace BookListTask
{
    
    public class ReadingList
    {
        private List<Book> books;

        public int Count => books.Count;

        public ReadingList()
        {
            books = new List<Book>();
        }

        public ReadingList(params Book[] initialBooks)
        {
            books = new List<Book>(initialBooks);
        }

        public void Add(Book book)
        {
            if (book == null)
                throw new ArgumentNullException(nameof(book));
            if (books.Contains(book))
                throw new InvalidOperationException($"Книга \"{book.Title}\" вже є у списку.");
            books.Add(book);
        }

        public bool Remove(Book book)
        {
            if (book == null)
                throw new ArgumentNullException(nameof(book));
            return books.Remove(book);
        }

        public bool Contains(Book book) => books.Contains(book);

        public Book this[int index]
        {
            get
            {
                if (index < 0 || index >= books.Count)
                    throw new IndexOutOfRangeException("Індекс поза межами списку.");
                return books[index];
            }
            set
            {
                if (index < 0 || index >= books.Count)
                    throw new IndexOutOfRangeException("Індекс поза межами списку.");
                if (value == null)
                    throw new ArgumentNullException(nameof(value));
                books[index] = value;
            }
        }

        public Book this[string title]
        {
            get => books.FirstOrDefault(b => b.Title.Equals(title, StringComparison.OrdinalIgnoreCase));
        }

        public static ReadingList operator +(ReadingList list, Book book)
        {
            if (list == null || book == null)
                throw new ArgumentNullException();
            var newList = new ReadingList(list.books.ToArray());
            newList.Add(book);
            return newList;
        }

        public static ReadingList operator -(ReadingList list, Book book)
        {
            if (list == null || book == null)
                throw new ArgumentNullException();
            var newList = new ReadingList(list.books.ToArray());
            newList.Remove(book);
            return newList;
        }

        public static bool operator ==(ReadingList a, ReadingList b)
        {
            if (ReferenceEquals(a, b)) return true;
            if (a is null || b is null) return false;
            return a.books.OrderBy(b => b.Title).SequenceEqual(b.books.OrderBy(b => b.Title));
        }

        public static bool operator !=(ReadingList a, ReadingList b) => !(a == b);

        public override bool Equals(object obj)
        {
            if (obj is ReadingList other)
                return this == other;
            return false;
        }

        public override int GetHashCode()
        {

            return books.Aggregate(0, (hash, b) => hash ^ b.GetHashCode());
        }

        public override string ToString()
        {
            if (books.Count == 0)
                return "Список порожній.";
            return "Список книг:\n" + string.Join("\n", books.Select(b => "  • " + b));
        }
    }
}