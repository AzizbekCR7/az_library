using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library
{
    internal class Program
    {

        static void Main(string[] args)
        {
            Book book = new Book("Aziz", "Dramma", 10);
            book.Print();

            Library library = new Library();
            library.AddBook(new Book("Толстой", "Война и мир", 1200));
            library.AddBook(new Book("Толстой", "Анна Каренина", 800));
            library.AddBook(new Book("Пушкин", "Няня", 1));

            Console.WriteLine("Все книги:");
            library.PrintAll();

            Console.WriteLine("\nКниги Толстого");
            Book[] tolstoyBooks = library.FindByAuthor("Толстой");

            foreach (Book book1 in tolstoyBooks)
            {
                book1.Print();
            }
        }
    }

    class Book
    {
        private string author;
        public string Author
        {
            get
            {
                return author;
            }

            set
            {
                if (value == null)
                    Console.WriteLine("Имя автора не может быть пустым.");

                else
                    author = value;
            }
        }
        private string title;
        public string Title
        {
            get => title;

            set
            {
                if (value == null)
                    Console.WriteLine("Название произведения не может быть пустым.");

                else
                    title = value;
            }
        }
        private int pages;
        public int Pages
        {
            get => pages;

            set
            {
                if (value <= 0)
                    Console.WriteLine("Количество строниц не может быть отрицательными или равным нулю.");

                else
                    pages = value;
            }
        }

        public Book(string author, string title, int pages)
        {
            Author = author;
            Title = title;
            Pages = pages;
        }

        public void Print() => Console.WriteLine($"Author: {Author},title: {Title}, pages: {Pages}");
    }

    class Library
    {
        Book[] books = new Book[0];

        public void AddBook(Book book)
        {
            Book[] newArray = new Book[books.Length + 1];

            for (int i = 0; i < books.Length; i++)
                newArray[i] = books[i];

            newArray[books.Length] = book;
            books = newArray;
        }

        public void PrintAll()
        {
            foreach (Book book in books)
                book.Print();
        }

        public Book[] FindByAuthor(string author)
        {
            int count = 0;
            foreach (Book book in books)
            {
                if (book.Author == author)
                    count++;
            }

            Book[] result = new Book[count];

            int index = 0;
            foreach (Book book in books)
            {
                if (book.Author == author)
                {
                    result[index] = book;
                    index++;
                }
            }
            return result;
        }
    }
}
