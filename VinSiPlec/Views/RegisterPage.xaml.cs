using VinSiPlec.Services;
using VinSiPlec.ViewModel;

namespace VinSiPlec.Views;

public partial class RegisterPage : ContentPage
{
	public RegisterPage()
	{
		InitializeComponent();

		//Create AuthService with the database service
		var authService = new AuthService(App.Database);

		//set the binding context with the AuthService
		this.BindingContext = new RegisterViewModel(authService);
	}
}