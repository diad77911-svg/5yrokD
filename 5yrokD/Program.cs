using System;
using ShopTask;
using BookListTask;

namespace HomeworkNew
{
    class Program
    {
        static void Main(string[] args)
        {

            Console.WriteLine("2. Магазин\n");

            var shop1 = new Shop("АТБ", "вул. Лесі Українки, 5", 150.0);
            var shop2 = new Shop("Сільпо", "пр. Перемоги, 12", 220.5);

            Console.WriteLine(shop1);
            Console.WriteLine(shop2);

            var shop1Bigger = shop1 + 50.0;
            Console.WriteLine($"\n{shop1.Name} після +50: {shop1Bigger.Area:F2} кв.м.");

            try
            {
                var shop2Smaller = shop2 - 20.0;
                Console.WriteLine($"{shop2.Name} після -20: {shop2Smaller.Area:F2} кв.м.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Помилка: {ex.Message}");
            }

            Console.WriteLine($"\n{shop1.Name} == {shop2.Name}? {shop1 == shop2}");
            Console.WriteLine($"{shop1.Name} < {shop2.Name}? {shop1 < shop2}");
            Console.WriteLine($"{shop1.Name} > {shop2.Name}? {shop1 > shop2}");

            Console.WriteLine("\n\n3. Список книг\n");

            var book1 = new Book("1984", "Джордж Орвелл", 1949);
            var book2 = new Book("Майстер і Маргарита", "Михайло Булгаков", 1967);
            var book3 = new Book("Кобзар", "Тарас Шевченко", 1840);

            var myList = new ReadingList(book1, book2);
            Console.WriteLine(myList);

            myList.Add(book3);
            Console.WriteLine("\nПісля додавання \"Кобзар\":");
            Console.WriteLine(myList);

            Console.WriteLine($"\nПерша книга: {myList[0]}");

            var found = myList["1984"];
            Console.WriteLine($"Пошук за назвою \"1984\": {found}");

            var newBook = new Book("Гаррі Поттер", "Дж. Роулінг", 1997);
            var newList = myList + newBook;
            Console.WriteLine("\nПісля + (Гаррі Поттер):");
            Console.WriteLine(newList);

            var reducedList = newList - book1;
            Console.WriteLine("\nПісля - (видалення 1984):");
            Console.WriteLine(reducedList);

            Console.WriteLine($"\nЧи є \"Кобзар\" у списку? {myList.Contains(book3)}");
            Console.WriteLine($"Чи є \"Гаррі Поттер\"? {myList.Contains(newBook)}");

            var anotherList = new ReadingList(book2, book3);
            Console.WriteLine($"\nmyList == anotherList? {myList == anotherList}");
        }
    }
}