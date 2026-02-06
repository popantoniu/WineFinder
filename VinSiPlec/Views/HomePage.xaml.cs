using VinSiPlec.Services;
using VinSiPlec.ViewModel;


namespace VinSiPlec.Views;

public partial class HomePage : ContentPage
{
    private readonly HomePageViewModel _viewModel;
	public HomePage(DatabaseService databaseService)
	{
		InitializeComponent();
        _viewModel = new HomePageViewModel(databaseService);
        BindingContext = _viewModel;
    }
    async void OnLogoutClicked(object sender, EventArgs e)
    {
        // Create auth service and logout
        var authService = new AuthService(App.Database);
        authService.Logout();

        // Navigate back to login page
        await Shell.Current.GoToAsync("//login");
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.LoadWinesAsync();
    }
}