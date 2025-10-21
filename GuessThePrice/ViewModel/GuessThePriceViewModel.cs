using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using CommunityToolkit.Mvvm.Input;
using GuessThePrice.Model;

namespace GuessThePrice.ViewModel
{
    public class GuessThePriceViewModel : ViewModelBase
    {
        private GuessThePriceModel _m;

        private int _minprice {  get; set; }
        private int _maxprice { get; set; }
        private string _actualprice { get; set; }
        private int _oppriceguess { get; set; }
        private int _playerguess {  get; set; } 
        private string _winnertext { get; set; }
        private bool _isenabled { get; set; }


        public bool IsEnabled
        {
            get { return _isenabled; }
            set
            {
                if (_isenabled != value)
                {
                    _isenabled = value;
                    OnPropertyChanged(nameof(IsEnabled));
                }
            }
        }

        public int MinPrice
        {
            get { return _minprice; }
            set
            {
                if (_minprice != value)
                {
                    _minprice = value;
                    OnPropertyChanged(nameof(MinPrice));
                }
            }
        }

        public int OpPriceGuess
        {
            get { return _oppriceguess; }
            set
            {
                if (_oppriceguess != value)
                {
                    _oppriceguess = value;
                    OnPropertyChanged(nameof(OpPriceGuess));
                }
            }
        }

        public int PlayerPriceGuess
        {
            get { return _playerguess; }
            set
            {
                if (_playerguess != value)
                {
                    _playerguess = value;
                    OnPropertyChanged(nameof(PlayerPriceGuess));
                }
            }
        }


        public string WinnerText
        {
            get { return _winnertext; }
            set
            {
                if (_winnertext != value)
                {
                    _winnertext = value;
                    OnPropertyChanged(nameof(WinnerText));
                }
            }
        }


        public int MaxPrice
        {
            get { return _maxprice; }
            set
            {
                if (_maxprice != value)
                {
                    _maxprice = value;
                    OnPropertyChanged(nameof(MaxPrice));
                }
            }
        }

        public string ActualPrice
        {
            get { return _actualprice; }
            set
            {
                if (_actualprice != value)
                {
                    _actualprice = value;
                    OnPropertyChanged(nameof(ActualPrice));
                }
            }
        }

        public RelayCommand NextRoundCommand { get; set; }
        public RelayCommand PlayerGuessCommand { get; set; }


        public GuessThePriceViewModel(GuessThePriceModel _model) 
        {

            _m = _model;


            _m.SetUpNextRound += _m_SetUpNextRound;
            _m.AfterGuess += _m_AfterGuess;
            _m.GameEnd += _m_GameEnd;

            next();


            NextRoundCommand = new RelayCommand(next);
            PlayerPriceGuess = 0;
            PlayerGuessCommand = new RelayCommand(() => _m.AfterPlayerGuess(PlayerPriceGuess));

        }


        void next()
        {
            _m.NextRound();
            IsEnabled = true;
        }


        private void _m_GameEnd(object? sender, EventArgs e)
        {
            if (_m.OpponentPoints > _m.PlayerPoints) 
            {
                MessageBox.Show("After 10 rounds your opponent has won with " + _m.OpponentPoints + " points!");
            }
            else if (_m.PlayerPoints > _m.OpponentPoints)
            {
                MessageBox.Show("After 10 rounds you have won with " + _m.PlayerPoints + " points!");
            }
            else
            {
                MessageBox.Show("After 10 rounds both player have " + _m.PlayerPoints + " points, so it is a draw!");
            }

        }

        private void _m_AfterGuess(object? sender, GuessThePriceEventArgs e)
        {
            ActualPrice = e.ActualPrice;
            WinnerText = e.WinnerText;
            IsEnabled = false;
        }

        private void _m_SetUpNextRound(object? sender, GuessThePriceEventArgs e)
        {
            MinPrice = e.MinPrice;
            MaxPrice = e.MaxPrice;
            ActualPrice = e.ActualPrice;
            OpPriceGuess = e.OpPriceGuess;
            WinnerText = e.WinnerText;

        }
    }
}
