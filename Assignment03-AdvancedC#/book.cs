using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment03_AdvancedC_
{
    public class book
    {
        public string ISBN { get; set; }
        public string TITLE { get; set; }
        public string [] AUTHER { get; set; }
        public DateTime pUBLICATIONDate { get; set; }
        public decimal Price { get; set; }


        public book(string _ISBN,string _TITLE,string [] _AUTHER,DateTime _pUBLICATIONDate)
        {
            ISBN = _ISBN;
            TITLE = _TITLE;
            AUTHER = _AUTHER;
            pUBLICATIONDate = _pUBLICATIONDate;




        }
        public override string ToString() 
        {
            return $"ISBN: {ISBN}, TITLE: {TITLE}, AUTHOR(S): { AUTHER}, " +
                   $"Publication Date: {pUBLICATIONDate}, Price: {Price:C}";
        }

    
}
}
