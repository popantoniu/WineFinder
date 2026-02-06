using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using VinSiPlec.Models;
using VinSiPlec.Services;

namespace VinSiPlec.ViewModels
{
    public class WineShopsViewModel : INotifyPropertyChanged
    {
        private readonly DatabaseService _databaseService;
        private bool _isLoading;
        private ObservableCollection<WineShops> _wineShops;

        public WineShopsViewModel(DatabaseService wineShopService)
        {
            _databaseService = wineShopService;
            _wineShops = new ObservableCollection<WineShops>();

            ShowShopPopupCommand = new Command<WineShops>(OnShowShopPopup);

            LoadWineShopsAsync();
        }

        public ObservableCollection<WineShops> WineShops
        {
            get => _wineShops;
            set
            {
                _wineShops = value;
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

        public ICommand ShowShopPopupCommand { get; }

        private async void LoadWineShopsAsync()
        {
            try
            {
                IsLoading = true;
                var shops = await _databaseService.GetAllWineShopsAsync();

                WineShops.Clear();
                foreach (var shop in shops)
                {
                    WineShops.Add(shop);
                }
            }
            catch (Exception ex)
            {
               
                await Application.Current.MainPage.DisplayAlert("Error", $"Failed to load wine shops: {ex.Message}", "OK");
            }
            finally
            {
                IsLoading = false;
            }
        }

        private async void OnShowShopPopup(WineShops shop)
        {
            if (shop != null)
            {
                // Display shop details in a popup
                string details = $"Name: {shop.WineShopName}\n\n" +
                               $"Address: {shop.WineShopAddress}\n\n" +
                               $"Phone: {shop.PhoneNumber}\n\n" +
                               $"Email: {shop.Email}\n\n" +
                               $"Location: {shop.Latitude:F6}, {shop.Longitude:F6}";

                await Application.Current.MainPage.DisplayAlert("Shop Details", details, "OK");
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}