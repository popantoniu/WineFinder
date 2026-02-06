using VinSiPlec.Services;
using VinSiPlec.ViewModel;


namespace VinSiPlec.Views;

public partial class LoginPage : ContentPage
{
	public LoginPage()
	{
		InitializeComponent();
		//Create AuthService with the database service
		var authService = new AuthService(App.Database);
        // Set the BindingContext with the AuthService
        var viewModel = new LoginViewModel(authService);
        this.BindingContext = viewModel;

    }
}