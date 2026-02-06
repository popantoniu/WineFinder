using CommunityToolkit.Maui.Views;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using VinSiPlec.Models;
using VinSiPlec.Services;
using VinSiPlec.Views;
using VinSiPlec.ViewModels;

namespace VinSiPlec.ViewModel
{
    public class HomePageViewModel : INotifyPropertyChanged
    {
        private readonly DatabaseService _databaseService;
        private bool _isLoading;
        private ObservableCollection<Wine> _wines;

        public HomePageViewModel(DatabaseService databaseService)
        {
            _databaseService = databaseService;
            _wines = new ObservableCollection<Wine>();
            LoadWinesCommand = new Command(async () => await LoadWinesAsync());
            ShowWinePopupCommand = new Command<Wine>(OnWineTapped);
        }

        public ObservableCollection<Wine> Wines
        {
            get => _wines;
            set
            {
                _wines = value;
                OnPropertyChanged();
            }
        }

        public bool IsLoading
        {
            get => _isLoading;
            set
            {
                _isLoading = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(IsNotLoading));
            }
        }

        public bool IsNotLoading => !IsLoading;
        public Command LoadWinesCommand { get; }
        public ICommand ShowWinePopupCommand { get; }

        public async Task LoadWinesAsync()
        {
            try
            {
                IsLoading = true;
                
                await _databaseService.InsertSampleDataAsync();
                
                var wines = await _databaseService.GetWinesWithShopsAsync();
                Wines.Clear();
                foreach (var wine in wines)
                {
                    Wines.Add(wine);
                }
            }
            catch (Exception ex)
            {
                
                System.Diagnostics.Debug.WriteLine($"Error loading wines:{ex.Message}");
            }
            finally
            {
                IsLoading = false;
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        private async void OnWineTapped(Wine wine)
        {
            if (wine == null) return;
            try
            {
                
                var popup = new WineDetailsPopup(wine, OnEditWineRequested);
                var result = await Shell.Current.CurrentPage.ShowPopupAsync(popup);
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlert("Error", $"Could not show wine details: {ex.Message}", "OK");
            }
        }

        
        private async void OnEditWineRequested(Wine wine)
        {
            try
            {
                var editViewModel = new EditWineViewModel(
                    wine,
                    OnWineUpdated,
                    () => Shell.Current.Navigation.PopModalAsync());

                var editPage = new EditWinePopup(editViewModel);
                await Shell.Current.Navigation.PushModalAsync(editPage);
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlert("Error", $"Could not open edit dialog: {ex.Message}", "OK");
            }
        }

        
        private async void OnWineUpdated(Wine updatedWine)
        {
            try
            {
               
                await _databaseService.UpdateWineAsync(updatedWine);

                
                var existingWine = Wines.FirstOrDefault(w => w.WineID == updatedWine.WineID);
                if (existingWine != null)
                {
                    var index = Wines.IndexOf(existingWine);
                    Wines[index] = updatedWine;

                    
                    OnPropertyChanged(nameof(Wines));
                }

                
                await Shell.Current.DisplayAlert("Success", "Wine updated successfully!", "OK");
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlert("Error", $"Could not update wine: {ex.Message}", "OK");
            }
        }
    }
}
