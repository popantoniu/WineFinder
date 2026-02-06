using VinSiPlec.Services;

namespace VinSiPlec.Views;

public partial class ProfilePage : ContentPage
{
    public ProfilePage()
    {
        InitializeComponent();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        // Update profile information if a user is logged in
        if (App.CurrentUser != null)
        {
            UsernameLabel.Text = App.CurrentUser.Username;
            EmailLabel.Text = App.CurrentUser.Email;
        }
    }

    async void OnLogoutClicked(object sender, EventArgs e)
    {
        // Create auth service and logout
        var authService = new AuthService(App.Database);
        authService.Logout();

        // Navigate back to login page
        await Shell.Current.GoToAsync("//login");
    }
}
