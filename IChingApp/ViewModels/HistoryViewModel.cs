using IChingApp.Data;
using IChingApp.Models;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace IChingApp.ViewModels
{
    public class HistoryViewModel : BaseViewModel
    {
        private ObservableCollection<Reading> _readings;
        private Reading _selectedReading;
        private bool _hasReadings;

        public ObservableCollection<Reading> Readings
        {
            get => _readings;
            set { _readings = value; OnPropertyChanged(); }
        }

        public Reading SelectedReading
        {
            get => _selectedReading;
            set { _selectedReading = value; OnPropertyChanged(); }
        }

        public bool HasReadings
        {
            get => _hasReadings;
            set { _hasReadings = value; OnPropertyChanged(); }
        }

        public ICommand ClearCommand { get; }
        public ICommand RefreshCommand { get; }

        public HistoryViewModel()
        {
            ClearCommand = new RelayCommand(ExecuteClear);
            RefreshCommand = new RelayCommand(ExecuteRefresh);
            LoadReadings();
        }

        private void LoadReadings()
        {
            Readings = new ObservableCollection<Reading>(HistoryStore.All);
            HasReadings = Readings.Count > 0;
        }

        private void ExecuteClear(object parameter)
        {
            HistoryStore.Clear();
            LoadReadings();
        }

        private void ExecuteRefresh(object parameter)
        {
            LoadReadings();
        }
    }
}