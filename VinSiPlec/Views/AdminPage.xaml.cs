using VinSiPlec.ViewModel;
using VinSiPlec.Services;

namespace VinSiPlec.Views;

public partial class AdminPage : ContentPage
{
    public AdminPage()
    {
        InitializeComponent();

        // Check if current user is admin before proceeding
        if (!IsCurrentUserAdmin())
        {
            // Redirect non-admin users
            RedirectToMainPage();
            return;
        }

        // Set up the view model with dependency injection or manual creation
        var authService = new AuthService(App.Database);
        var userService = new UserService(App.Database); // You'll need to create this
        BindingContext = new AdminViewModel(authService, userService);
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        // Double-check admin access on page appearing
        if (!IsCurrentUserAdmin())
        {
            RedirectToMainPage();
        }
    }

    private bool IsCurrentUserAdmin()
    {
        return App.CurrentUser != null && App.CurrentUser.Role == "Admin";
    }

    private async void RedirectToMainPage()
    {
        await DisplayAlert("Access Denied", "You don't have permission to access this page.", "OK");
        await Shell.Current.GoToAsync("///main");
    }
}