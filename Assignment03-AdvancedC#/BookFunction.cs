using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment03_AdvancedC_
{
    internal class BookFunction
    {
        public static string GetTITLE(book book) { return book.TITLE; }

        public static string GetAuther(book book)
        {
            string result = "";

            foreach (string author in book.AUTHER)
            {
                result += author + ", ";
            }


            if (result.EndsWith(", "))
                result = result.Substring(0, result.Length - 2);

            return result;
        }
        public static string GetPrice(book book)
        {
            return book.Price.ToString("C");
        }
    }
}
