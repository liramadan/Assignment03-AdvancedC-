using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment03_AdvancedC_
{
    //public delegate string BookProcessor(book b);
    public class BookManager
    {
        //public static void ProcessBooks(List<book> books, BookProcessor processor)
        //{
        //    foreach (var b in books)
        //    {
        //        Console.WriteLine(processor(b)); 
        //    }
        //}
        public static void ProcessBooks(List<book> books, Func<book, string> processor)
        {
            foreach (var b in books)
            {
                Console.WriteLine(processor(b));
            }
        }
    }
}
