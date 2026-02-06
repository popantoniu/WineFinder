using Microsoft.Maui.Controls.Maps;
using Microsoft.Maui.Maps;
using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations.Schema;
using VinSiPlec.Models;
using VinSiPlec.ViewModel;

namespace VinSiPlec.Views;

public partial class SearchPage : ContentPage
{
	private readonly SearchPageViewModel _viewModel;
	private List<WineShops> _allWineShops;
	private List<Wine> _allWines;
	private Timer _searchTimer;
	public SearchPage()
	{
		InitializeComponent();
		_viewModel = new SearchPageViewModel();
		BindingContext = _viewModel;

		LoadData();
		SetupLocationAndMap();
	}
	private async void LoadData()
	{
		try
		{
			LoadingIndicator.IsVisible = true;
			LoadingIndicator.IsRunning = true;

			// database init

			await App.Database.InsertSampleDataAsync();
			await App.Database.UpdateStockWithSQL();

			//Load data 
			_allWineShops = await GetAllWineShopsAsync();
			_allWines = await GetAllWinesAsync();

			// DEBUG: Check

			System.Diagnostics.Debug.WriteLine($"WineShops Count:{_allWineShops?.Count ?? 0}");
			System.Diagnostics.Debug.WriteLine($"Wine Count:{_allWines?.Count ?? 0}");
            if (_allWineShops?.Count == 0)
            {
                await DisplayAlert("Debug", "No wine shops found in database!", "OK");
            }

            if (_allWines?.Count == 0)
            {
                await DisplayAlert("Debug", "No wines found in database!", "OK");
            }

            //Display all shops initially
            DisplayWineShopsOnMap(_allWineShops);

		}
		catch(Exception ex)
		{
			await DisplayAlert("Error", $"Failed to load data:{ex.Message}", "OK");
		}
		finally
		{
			LoadingIndicator.IsVisible = false;
			LoadingIndicator.IsRunning = false;
		}
	}
	private async void SetupLocationAndMap()
	{
		try
		{
			//Request location permission
			var status = await Permissions.RequestAsync<Permissions.LocationWhenInUse>();

			if(status == PermissionStatus.Granted)
			{
				// Get current location
				var location = await Geolocation.GetLocationAsync(new GeolocationRequest
				{
					DesiredAccuracy = GeolocationAccuracy.Medium,
					Timeout = TimeSpan.FromSeconds(10)
				});
				if(location != null)
				{
					//center map on user location
					var userLocation = new Location(location.Latitude, location.Longitude);
					var mapSpan = MapSpan.FromCenterAndRadius(userLocation, Distance.FromKilometers(10));
					WineShopMap.MoveToRegion(mapSpan);
				}
				else
				{
					//Fallback to Timisoara if location fails
					var timisoaraLocation = new Location(45.7489, 21.2087);
					var mapSpan = MapSpan.FromCenterAndRadius(timisoaraLocation, Distance.FromKilometers(10));
					WineShopMap.MoveToRegion(mapSpan);
				}
			}
			else
			{
                //No permission - default to Timisoara
                var timisoaraLocation = new Location(45.7489, 21.2087);
                var mapSpan = MapSpan.FromCenterAndRadius(timisoaraLocation, Distance.FromKilometers(10));
                WineShopMap.MoveToRegion(mapSpan);
                await DisplayAlert("Permission Required", "Location permission is needed to show your position on the map.", "OK");
			}
		}
		catch (Exception ex)
		{
            // error - default to Timisoara
            var timisoaraLocation = new Location(45.7489, 21.2087);
            var mapSpan = MapSpan.FromCenterAndRadius(timisoaraLocation, Distance.FromKilometers(10));
            WineShopMap.MoveToRegion(mapSpan);
            await DisplayAlert("Location Error", $"Could not get current location:{ex.Message}", "OK");
		}
	}
	private void OnSearchTextChanged(object sender, TextChangedEventArgs e)
	{
		// use a timer to debounce the search to avoid too many API calls
		_searchTimer?.Dispose();
		_searchTimer = new Timer(async _ => await PerformSearch(e.NewTextValue), null, 500, Timeout.Infinite);
	}
	private async void OnSearchButtonPressed(object sender, EventArgs e)
	{
		var searchBar = sender as SearchBar;
		await PerformSearch(searchBar?.Text);
	}
	private async Task PerformSearch(string searchText)
	{
		await MainThread.InvokeOnMainThreadAsync(() =>
		{
			try
			{
				if (string.IsNullOrWhiteSpace(searchText))
				{
					// Show all shops if search is empty
					DisplayWineShopsOnMap(_allWineShops);
					return;
				}
				// Find wines matching the search text
				var matchingWines = _allWines
					.Where(w => w.WineName.Contains(searchText, StringComparison.OrdinalIgnoreCase))
					.ToList();

				if (!matchingWines.Any())
				{
					//No wines found - clear the map
					WineShopMap.Pins.Clear();
					return;
				}
				// Find shops that have these wines

				var shopIdsWithMatchingWines = matchingWines.Select(w => w.ShopId).Distinct();
				var shopsWithMatchingWines = _allWineShops
					.Where(shop => shopIdsWithMatchingWines.Contains(shop.WineShopID))
					.ToList();

				//Display only these shops on the map 
				DisplayWineShopsOnMap(shopsWithMatchingWines);

			}
			catch(Exception ex)
			{
				DisplayAlert("Search Error", $"Error during search: {ex.Message}", "OK");
			}
		});
	}
	private void DisplayWineShopsOnMap(List<WineShops> wineShops)
	{
		// Clear existing pins
		WineShopMap.Pins.Clear();

		// Add pins for each wine shop 
		foreach(var shop in wineShops)
		{
			var pin = new Pin
			{
				Label = shop.WineShopName,
				Address = shop.WineShopAddress,
				Type = PinType.Place,
				Location = new Location(shop.Latitude, shop.Longitude)
			};

			// Add tap event to show shop details
			pin.MarkerClicked += async (s, args) =>
			{
				await ShowShopDetails(shop);
			};
			WineShopMap.Pins.Add(pin);
		}
	}
	private async Task ShowShopDetails(WineShops shop)
	{
		var winesInShop = _allWines.Where(w => w.ShopId == shop.WineShopID).ToList();
		var wineNames = string.Join(", ", winesInShop.Select(w=> w.WineName));
		var message = $"Address: {shop.WineShopAddress}\n"+
					  $"Phone:{shop.PhoneNumber}\n" +
					  $"Email:{shop.Email}\n\n" +
					  $"Available Wines: {(string.IsNullOrEmpty(wineNames) ? "None" : wineNames)}";

		await DisplayAlert(shop.WineShopName, message, "OK");
	}
	private async Task<List<WineShops>> GetAllWineShopsAsync() 
	{
		return await App.Database.GetWineShopsAsync();
	}
	private async Task<List<Wine>> GetAllWinesAsync()
	{
		return await App.Database.GetWineAsync();
	}
    protected override void OnDisappearing()
    {
        base.OnDisappearing();
		_searchTimer?.Dispose();
    }

}