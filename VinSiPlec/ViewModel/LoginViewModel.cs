using System.ComponentModel;
using System.Windows.Input;
using VinSiPlec.Services;
using VinSiPlec.Views;

namespace VinSiPlec.ViewModel
{
    public class LoginViewModel : INotifyPropertyChanged
    {
        private readonly AuthService _authService;

        public event PropertyChangedEventHandler PropertyChanged;

        private string _username;
        public string Username
        {
            get => _username;
            set
            {
                if (_username != value)
                {
                    _username = value;
                    OnPropertyChanged(nameof(Username));
                }
            }
        }


        private string _password;
        public string Password
        {
            get => _password;
            set
            {
                if (_password != value)
                {
                    _password = value;
                    OnPropertyChanged(nameof(Password));

                }

            }
        }

        private bool _isBusy;
        public bool IsBusy
        {
            get => _isBusy;
            set
            {
                if (_isBusy != value)
                {
                    _isBusy = value;
                    OnPropertyChanged(nameof(IsBusy));
                }
            }
        }

        private string _errorMessage;
        public string ErrorMessage
        {
            get => _errorMessage;
            set
            {
                if(_errorMessage != value)
                {
                    _errorMessage = value;
                    OnPropertyChanged(nameof(ErrorMessage));
                }
            }
        }

        public ICommand LoginCommand { get; }
        public ICommand RegisterCommand { get; }

        public LoginViewModel(AuthService authService)
        {
            _authService = authService;

            LoginCommand = new Command(async () => await Login());
            RegisterCommand = new Command(async () =>
            {
                try
                {
                    var registerPage = new RegisterPage();
                    registerPage.BindingContext = new RegisterViewModel(_authService);
                    await Application.Current.MainPage.Navigation.PushAsync(registerPage);
                }
                catch (Exception ex)
                {
                    await Application.Current.MainPage.DisplayAlert("Error", ex.Message, "OK");
                }
            });
        }

        private async Task Login()
        {
            if (IsBusy) 
            {
                return;
            }
            IsBusy = true;
            ErrorMessage = string.Empty;

            try
            {
                var user = await _authService.LoginAsync(Username, Password);
                if (user != null)
                {
                    // Navigate based on user role
                    if (user.Role == "Admin")
                    {
                        await Shell.Current.GoToAsync("admin"); // Navigate to admin page
                    }
                    else
                    {
                        await Shell.Current.GoToAsync("///main"); // Navigate to main page
                    }
                }
                else
                {
                    ErrorMessage = "Invalid Username or password";
                }
            }
            catch (Exception ex) 
            {
                ErrorMessage = $"Login failed:{ex.Message}";
            }
            finally
            {
                IsBusy = false;
            }
        }
        private async Task GoToRegister()
        {
            //await Shell.Current.GoToAsync("//register");
            //await Application.Current.MainPage.Navigation.PushAsync(new RegisterPage());
            var authService = new AuthService(App.Database);
            var registerPage = new RegisterPage();
            registerPage.BindingContext = new RegisterViewModel(authService);

            // Navigate using PushAsync
            await Application.Current.MainPage.Navigation.PushAsync(registerPage);
        }
        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
