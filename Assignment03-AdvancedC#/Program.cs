using Assignment03_AdvancedC_;

class Program
{
    static void Main(string[] args)
    {
        #region Create User Defined Delegate with the same signature of methods existed in Bookfunctions class.

        //List<book> books = new List<book>
        //{
        //    new book("001", "C# Basics", new string[] { "Ali" }, new DateTime(2020, 1, 1)),
        //    new book("002", "Advanced C#", new string[] { "Ahmed", "Sara" }, new DateTime(2021, 5, 20))
        //};

        //Console.WriteLine("Titles:");
        //BookManager.ProcessBooks(books, BookFunction.GetTITLE);

        //Console.WriteLine("\nAuthors:");
        //BookManager.ProcessBooks(books, BookFunction.GetAuther);

        //Console.WriteLine("\nPrices:");
        //BookManager.ProcessBooks(books, BookFunction.GetPrice);
        #endregion

        #region Use the Proper build in delegate. 

        //List<book> books = new List<book>
        //{
        //    new book("001", "C# Basics", new string[] { "Ali" }, new DateTime(2020, 1, 1)),
        //    new book("002", "Advanced C#", new string[] { "Ahmed", "Sara" }, new DateTime(2021, 5, 20))
        //};

        //Console.WriteLine("Titles:");
        //BookManager.ProcessBooks(books, BookFunction.GetTITLE);

        //Console.WriteLine("\nAuthors:");
        //BookManager.ProcessBooks(books, BookFunction.GetAuther);

        //Console.WriteLine("\nPrices:");
        //BookManager.ProcessBooks(books, BookFunction.GetPrice);
        #endregion

        #region Anonymous Method (GetISBN)
        List<book> books = new List<book>
        {
            new book("123", "C#", new string[] { "Ali" }, new DateTime(2020, 1, 1)),
            new book("456", "Java", new string[] { "Sara" }, new DateTime(2021, 5, 15))
        };

        Console.WriteLine("ISBNs using Anonymous Method:");
        BookManager.ProcessBooks(books, delegate (book b) {
            return b.ISBN;
        });

        Console.WriteLine("\nISBNs using Lambda:");
        BookManager.ProcessBooks(books, b => b.ISBN);
        #endregion
    }
}
