using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GuessThePrice.Model
{
    public class GuessThePriceEventArgs
    {
        public int MinPrice { get; set; }
        public int MaxPrice { get; set; }
        public string ActualPrice { get; set; }
        public int OpPriceGuess {  get; set; }
        public string WinnerText { get; set; }


        public GuessThePriceEventArgs(int _minprice, int _maxprice, string _actualprice, int _oppriceguess, string _winnertext) 
        {
            MinPrice = _minprice;
            MaxPrice = _maxprice;
            ActualPrice = _actualprice;
            OpPriceGuess = _oppriceguess;
            WinnerText = _winnertext;
        }


    }
}
