using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using CommunityToolkit.Mvvm.Input;
using GuessThePrice.ViewModel;

namespace GuessThePrice.Model
{
    public class GuessThePriceModel
    {

        private int _minprice { get; set; }
        private int _maxprice { get; set; }
        private string _actualprice { get; set; }
        private int _oppriceguess { get; set; }

        private int _opPoints {  get; set; }
        private int _playerPonts { get; set; }
        private int _rounds { get; set; }

        public int PlayerPoints { get { return _playerPonts; } }
        public int OpponentPoints { get { return _opPoints; } }


        private Random _random;

        public event EventHandler<GuessThePriceEventArgs> SetUpNextRound;
        public event EventHandler<GuessThePriceEventArgs> AfterGuess;
        public event EventHandler<EventArgs> GameEnd;

        public GuessThePriceModel()
        {
            _random = new Random();
            _playerPonts = 0;
            _opPoints = 0;
            _rounds = 1;
            
        }


        public void NextRound()
        {
            _minprice = _random.Next(1, 201);
            _maxprice = _random.Next(900, 1201);
            _actualprice = Convert.ToString(_random.Next(_minprice, _maxprice));
            _oppriceguess = _random.Next(_minprice, _maxprice);
            SetUpNextRound.Invoke(this, new GuessThePriceEventArgs(_minprice, _maxprice, "????" , _oppriceguess, ""));
            _rounds++;
            

        }

        public void AfterPlayerGuess(int _playerguess)
        {
            if (_oppriceguess < Convert.ToInt32(_actualprice) && _playerguess < Convert.ToInt32(_actualprice))
            {
                if(_oppriceguess > _playerguess)
                {
                    _opPoints++;

                    AfterGuess.Invoke(this, new GuessThePriceEventArgs(_minprice,_maxprice,_actualprice,_oppriceguess, "Opponent Won this round!"));
                }
                else
                {

                    _playerPonts++;
                    AfterGuess.Invoke(this, new GuessThePriceEventArgs(_minprice, _maxprice, _actualprice, _oppriceguess, "Player Won this round!"));
                }
            }
            else if (_oppriceguess > Convert.ToInt32(_actualprice) && _playerguess > Convert.ToInt32(_actualprice))
            {
                AfterGuess.Invoke(this, new GuessThePriceEventArgs(_minprice, _maxprice, _actualprice, _oppriceguess, "Both players went over!"));
            }
            else if (_oppriceguess > Convert.ToInt32(_actualprice))
            {
                _playerPonts++;
                AfterGuess.Invoke(this, new GuessThePriceEventArgs(_minprice, _maxprice, _actualprice, _oppriceguess, "Player Won this round!"));
            }
            else if (_playerguess > Convert.ToInt32(_actualprice))
            {
                _opPoints++;
                AfterGuess.Invoke(this, new GuessThePriceEventArgs(_minprice, _maxprice, _actualprice, _oppriceguess, "Opponent Won this round!"));

            }


            if (_rounds == 10)
            {
                GameEnd.Invoke(this, new EventArgs());
            }
        }

    }
}
