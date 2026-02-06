using CommunityToolkit.Maui.Views;
using VinSiPlec.Models;
using VinSiPlec.ViewModel;
using VinSiPlec.ViewModels;

namespace VinSiPlec.Views;

public partial class WineDetailsPopup : Popup
{
	public Wine Wine { get; set; }
    public WineDetailsPopup(Wine wine, Action<Wine> onEditRequested)
	{
		InitializeComponent();
        Wine = wine;
        BindingContext = wine;
    }


    private void OnCloseClicked(object sender, EventArgs e)
    {
        Close();
    }

    private async void OnPhoneNumberTapped(object sender, EventArgs e)
    {
        if (Wine?.Shop?.PhoneNumber != null)
        {
            try
            {
                var phoneNumber = Wine.Shop.PhoneNumber;
                // Remove any formatting and add tel: prefix
                var cleanNumber = phoneNumber.Replace(" ", "").Replace("-", "");
                await Launcher.OpenAsync($"tel:{cleanNumber}");
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlert("Error", $"Could not open phone dialer: {ex.Message}", "OK");
            }
        }
    }

    private async void OnEmailTapped(object sender, EventArgs e)
    {
        if (Wine?.Shop?.Email != null)
        {
            try
            {
                var email = Wine.Shop.Email;
                var subject = $"Inquiry about {Wine.WineName}";
                var body = $"Hello,\n\nI am interested in the wine: {Wine.WineName} from {Wine.WineBrand}.\n\nThank you.";

                await Launcher.OpenAsync($"mailto:{email}?subject={Uri.EscapeDataString(subject)}&body={Uri.EscapeDataString(body)}");
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlert("Error", $"Could not open email client: {ex.Message}", "OK");
            }
        }
    }

    private async void OnViewMapClicked(object sender, EventArgs e)
    {
        if (Wine?.Shop?.Latitude != null && Wine?.Shop?.Longitude != null)
        {
            try
            {
                var lat = Wine.Shop.Latitude;
                var lng = Wine.Shop.Longitude;
                var name = Wine.Shop.WineShopName;

                // Try to open in native map app
                var location = new Location(lat, lng);
                var options = new MapLaunchOptions
                {
                    Name = name,
                    NavigationMode = NavigationMode.None
                };

                await Map.OpenAsync(location, options);
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlert("Error", $"Could not open map: {ex.Message}", "OK");
            }
        }
    }

    private async void OnEditWineClicked(object sender, EventArgs e)
    {
        var editPage = new EditWinePopup(
        new EditWineViewModel(
            Wine,
            onSave: updatedWine =>
            {
                BindingContext = null;
                BindingContext = updatedWine;
            },
            onClose: async () =>
            {
                await App.Current.MainPage.Navigation.PopModalAsync(); // Close modal
            }
        )
        );

        await App.Current.MainPage.Navigation.PushModalAsync(editPage);
        Close(); // Close popup after navigating
    }
}