using IChingApp.Data;
using IChingApp.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Input;

namespace IChingApp.ViewModels
{
    public class OracleViewModel : BaseViewModel
    {
        private readonly List<Hexagram> _hexagrams;
        private readonly Random _random = new Random();

        private string _question = string.Empty;
        private string _hexagramName = string.Empty;
        private string _hexagramChinese = string.Empty;
        private string _hexagramNumber = string.Empty;
        private string _hexagramDescription = string.Empty;
        private string _hexagramJudgment = string.Empty;
        private string _hexagramLines = string.Empty;
        private string _coinResults = string.Empty;
        private bool _hasResult = false;
        private string _validationMessage = string.Empty;

        public string Question
        {
            get => _question;
            set { _question = value; OnPropertyChanged(); ValidationMessage = string.Empty; }
        }

        public string HexagramName
        {
            get => _hexagramName;
            set { _hexagramName = value; OnPropertyChanged(); }
        }

        public string HexagramChinese
        {
            get => _hexagramChinese;
            set { _hexagramChinese = value; OnPropertyChanged(); }
        }

        public string HexagramNumber
        {
            get => _hexagramNumber;
            set { _hexagramNumber = value; OnPropertyChanged(); }
        }

        public string HexagramDescription
        {
            get => _hexagramDescription;
            set { _hexagramDescription = value; OnPropertyChanged(); }
        }

        public string HexagramJudgment
        {
            get => _hexagramJudgment;
            set { _hexagramJudgment = value; OnPropertyChanged(); }
        }

        public string HexagramLines
        {
            get => _hexagramLines;
            set { _hexagramLines = value; OnPropertyChanged(); }
        }

        public string CoinResults
        {
            get => _coinResults;
            set { _coinResults = value; OnPropertyChanged(); }
        }

        public bool HasResult
        {
            get => _hasResult;
            set { _hasResult = value; OnPropertyChanged(); }
        }

        public string ValidationMessage
        {
            get => _validationMessage;
            set { _validationMessage = value; OnPropertyChanged(); }
        }

        public ICommand AskCommand { get; }

        public OracleViewModel()
        {
            _hexagrams = HexagramData.GetAll();
            AskCommand = new RelayCommand(ExecuteAsk, CanAsk);
        }

        private bool CanAsk(object parameter)
        {
            return !string.IsNullOrWhiteSpace(_question);
        }

        private void ExecuteAsk(object parameter)
        {
            if (string.IsNullOrWhiteSpace(_question))
            {
                ValidationMessage = "Сформулюй своє запитання перед тим, як звернутись до оракула.";
                return;
            }

            if (_question.Trim().Length < 5)
            {
                ValidationMessage = "Запитання надто коротке. Будь більш конкретним.";
                return;
            }

            var coinLines = new StringBuilder();
            var lineResults = new StringBuilder();

            for (int i = 0; i < 6; i++)
            {
                int coin1 = _random.Next(0, 2);
                int coin2 = _random.Next(0, 2);
                int coin3 = _random.Next(0, 2);
                int sum = coin1 + coin2 + coin3;

                string lineType = (sum >= 2) ? "1" : "0";
                coinLines.Append(lineType);

                string symbol = (sum >= 2) ? "─────" : "── ──";
                lineResults.AppendLine(symbol);
            }

            string linesCode = coinLines.ToString();
            var hexagram = FindHexagramByLines(linesCode) ?? _hexagrams[_random.Next(_hexagrams.Count)];

            HistoryStore.Add(new Reading
            {
                Id = HistoryStore.Count + 1,
                Question = _question,
                ResultHexagram = hexagram,
                Date = DateTime.Now,
                CoinResults = linesCode
            });

            HexagramName = hexagram.Name;
            HexagramChinese = hexagram.ChineseName;
            HexagramNumber = $"Гексаграма №{hexagram.Number}";
            HexagramDescription = hexagram.Description;
            HexagramJudgment = hexagram.Judgment;
            HexagramLines = lineResults.ToString();
            CoinResults = linesCode;
            HasResult = true;
            ValidationMessage = string.Empty;
        }

        private Hexagram? FindHexagramByLines(string lines)
        {
            foreach (var h in _hexagrams)
            {
                if (h.Lines == lines)
                    return h;
            }
            return null;
        }
    }
}