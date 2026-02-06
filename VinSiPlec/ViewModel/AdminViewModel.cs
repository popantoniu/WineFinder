using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Input;
using VinSiPlec.Models;
using VinSiPlec.Services;
using Microcharts;
using SkiaSharp;

namespace VinSiPlec.ViewModel
{
    public class AdminViewModel : INotifyPropertyChanged
    {
        private readonly AuthService _authService;
        private readonly UserService _userService;
        private readonly DatabaseService _databaseService; 

        public event PropertyChangedEventHandler PropertyChanged;

        private ObservableCollection<User> _users;
        public ObservableCollection<User> Users
        {
            get => _users;
            set
            {
                if (_users != value)
                {
                    _users = value;
                    OnPropertyChanged(nameof(Users));
                    UpdateStatistics();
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
                if (_errorMessage != value)
                {
                    _errorMessage = value;
                    OnPropertyChanged(nameof(ErrorMessage));
                }
            }
        }

        private User _selectedUser;
        public User SelectedUser
        {
            get => _selectedUser;
            set
            {
                if (_selectedUser != value)
                {
                    _selectedUser = value;
                    OnPropertyChanged(nameof(SelectedUser));
                }
            }
        }

        
        private int _totalUsersCount;
        public int TotalUsersCount
        {
            get => _totalUsersCount;
            set
            {
                if (_totalUsersCount != value)
                {
                    _totalUsersCount = value;
                    OnPropertyChanged(nameof(TotalUsersCount));
                }
            }
        }

        private int _onlineUsersCount = 1;
        public int OnlineUsersCount
        {
            get => _onlineUsersCount;
            set
            {
                if (_onlineUsersCount != value)
                {
                    _onlineUsersCount = value;
                    OnPropertyChanged(nameof(OnlineUsersCount));
                }
            }
        }

        private int _adminUsersCount;
        public int AdminUsersCount
        {
            get => _adminUsersCount;
            set
            {
                if (_adminUsersCount != value)
                {
                    _adminUsersCount = value;
                    OnPropertyChanged(nameof(AdminUsersCount));
                }
            }
        }

        private int _regularUsersCount;
        public int RegularUsersCount
        {
            get => _regularUsersCount;
            set
            {
                if (_regularUsersCount != value)
                {
                    _regularUsersCount = value;
                    OnPropertyChanged(nameof(RegularUsersCount));
                }
            }
        }

        private ObservableCollection<ChartEntry> _wineColorChartData;
        public ObservableCollection<ChartEntry> WineColorChartData
        {
            get => _wineColorChartData;
            set
            {
                if (_wineColorChartData != value)
                {
                    _wineColorChartData = value;
                    OnPropertyChanged(nameof(WineColorChartData));
                    OnPropertyChanged(nameof(WineColorChart));
                }
            }
        }

        private ObservableCollection<ChartEntry> _stockValueChartData;
        public ObservableCollection<ChartEntry> StockValueChartData
        {
            get => _stockValueChartData;
            set
            {
                if (_stockValueChartData != value)
                {
                    _stockValueChartData = value;
                    OnPropertyChanged(nameof(StockValueChartData));
                    OnPropertyChanged(nameof(StockValueChart));
                }
            }
        }

        private ObservableCollection<ChartEntry> _averagePriceChartData;
        public ObservableCollection<ChartEntry> AveragePriceChartData
        {
            get => _averagePriceChartData;
            set
            {
                if (_averagePriceChartData != value)
                {
                    _averagePriceChartData = value;
                    OnPropertyChanged(nameof(AveragePriceChartData));
                    OnPropertyChanged(nameof(AveragePriceChart));
                }
            }
        }

        
        public DonutChart WineColorChart => WineColorChartData?.Any() == true
            ? new DonutChart { Entries = WineColorChartData, LabelTextSize = 18f }
            : null;

        public BarChart StockValueChart => StockValueChartData?.Any() == true
            ? new BarChart { Entries = StockValueChartData, LabelTextSize = 18f }
            : null;

        public BarChart AveragePriceChart => AveragePriceChartData?.Any() == true
            ? new BarChart { Entries = AveragePriceChartData, LabelTextSize = 18f }
            : null;

        public ICommand LoadUsersCommand { get; }
        public ICommand DeleteUserCommand { get; }
        public ICommand ToggleUserRoleCommand { get; }
        public ICommand RefreshCommand { get; }
        public ICommand RefreshChartsCommand { get; }
        public ICommand LogoutCommand { get; }

        
        public AdminViewModel(AuthService authService, UserService userService, DatabaseService databaseService = null)
        {
            _authService = authService;
            _userService = userService;
            _databaseService = databaseService; 

            Users = new ObservableCollection<User>();

            LoadUsersCommand = new Command(async () => await LoadUsers());
            DeleteUserCommand = new Command<User>(async (user) => await DeleteUser(user));
            ToggleUserRoleCommand = new Command<User>(async (user) => await ToggleUserRole(user));
            RefreshCommand = new Command(async () => await LoadUsers());
            RefreshChartsCommand = new Command(async () => await RefreshChartsAsync());
            LogoutCommand = new Command(async () => await Logout());

           
            GenerateSampleChartData();
            UpdateStatistics();

            
            _ = Task.Run(async () => await InitializeAsync());
        }

        
        private async Task InitializeAsync()
        {
            try
            {
                await LoadUsers();
                await RefreshChartsAsync();
            }
            catch (Exception ex)
            {
                
                await MainThread.InvokeOnMainThreadAsync(() =>
                {
                    ErrorMessage = $"Initialization failed: {ex.Message}";
                });
            }
        }

        private async Task LoadUsers()
        {
            if (IsBusy)
                return;

            await MainThread.InvokeOnMainThreadAsync(() => IsBusy = true);
            await MainThread.InvokeOnMainThreadAsync(() => ErrorMessage = string.Empty);

            try
            {
                var users = await _userService.GetAllUsersAsync();

                await MainThread.InvokeOnMainThreadAsync(() =>
                {
                    Users.Clear();
                    foreach (var user in users)
                    {
                        Users.Add(user);
                    }
                    UpdateStatistics();
                });

                await RefreshChartsAsync();
            }
            catch (Exception ex)
            {
                await MainThread.InvokeOnMainThreadAsync(() =>
                {
                    ErrorMessage = $"Failed to load users: {ex.Message}";
                });
            }
            finally
            {
                await MainThread.InvokeOnMainThreadAsync(() => IsBusy = false);
            }
        }

        private async Task DeleteUser(User user)
        {
            if (user == null || IsBusy)
                return;

            if (user.UserID == App.CurrentUser?.UserID)
            {
                ErrorMessage = "You cannot delete your own account";
                return;
            }

            bool confirm = await Application.Current.MainPage.DisplayAlert(
                "Confirm Delete",
                $"Are you sure you want to delete user '{user.Username}'?",
                "Yes", "No");

            if (!confirm)
                return;

            IsBusy = true;
            ErrorMessage = string.Empty;

            try
            {
                var result = await _userService.DeleteUserAsync(user.UserID);
                if (result)
                {
                    Users.Remove(user);
                    UpdateStatistics();
                    await Application.Current.MainPage.DisplayAlert("Success", "User deleted successfully", "OK");
                }
                else
                {
                    ErrorMessage = "Failed to delete user";
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Failed to delete user: {ex.Message}";
            }
            finally
            {
                IsBusy = false;
            }
        }

        private async Task ToggleUserRole(User user)
        {
            if (user == null || IsBusy)
                return;

            if (user.UserID == App.CurrentUser?.UserID)
            {
                ErrorMessage = "You cannot change your own role";
                return;
            }

            IsBusy = true;
            ErrorMessage = string.Empty;

            try
            {
                string newRole = user.Role == "Admin" ? "User" : "Admin";
                var result = await _userService.UpdateUserRoleAsync(user.UserID, newRole);

                if (result)
                {
                    user.Role = newRole;
                    OnPropertyChanged(nameof(Users));
                    UpdateStatistics();
                    await Application.Current.MainPage.DisplayAlert("Success", $"User role updated to {newRole}", "OK");
                }
                else
                {
                    ErrorMessage = "Failed to update user role";
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Failed to update user role: {ex.Message}";
            }
            finally
            {
                IsBusy = false;
            }
        }

        private async Task Logout()
        {
            try
            {
                App.CurrentUser = null;
                await Shell.Current.GoToAsync("///login");
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Logout failed: {ex.Message}";
            }
        }

        private async Task RefreshChartsAsync()
        {
            try
            {
                if (_databaseService != null)
                {
                    var wines = await _databaseService.GetAllWinesAsync();
                    var wineShops = await _databaseService.GetAllWineShopsAsync();

                    await MainThread.InvokeOnMainThreadAsync(async () =>
                    {
                        await GenerateWineColorChartData(wines);
                        await GenerateStockValueChartData(wines, wineShops);
                        await GenerateAveragePriceChartData(wines);
                    });
                }
                else
                {
                    
                    await MainThread.InvokeOnMainThreadAsync(() =>
                    {
                        GenerateSampleChartData();
                    });
                }
            }
            catch (Exception ex)
            {
                await MainThread.InvokeOnMainThreadAsync(() =>
                {
                    ErrorMessage = $"Error loading chart data: {ex.Message}";
                    GenerateSampleChartData(); 
                });
            }
        }

        private async Task GenerateWineColorChartData(IEnumerable<Wine> wines)
        {
            var colorGroups = wines.GroupBy(w => w.WineColor)
                                   .Select(g => new { Color = g.Key, Count = g.Count() })
                                   .OrderByDescending(x => x.Count)
                                   .ToList();

            var chartEntries = new List<ChartEntry>();
            var colors = new[] {
                SKColor.Parse("#FF6B6B"), SKColor.Parse("#4ECDC4"), SKColor.Parse("#45B7D1"),
                SKColor.Parse("#96CEB4"), SKColor.Parse("#FFEAA7"), SKColor.Parse("#DDA0DD")
            };

            for (int i = 0; i < colorGroups.Count && i < colors.Length; i++)
            {
                chartEntries.Add(new ChartEntry(colorGroups[i].Count)
                {
                    Label = colorGroups[i].Color,
                    ValueLabel = colorGroups[i].Count.ToString(),
                    Color = colors[i % colors.Length]
                });
            }

            WineColorChartData = new ObservableCollection<ChartEntry>(chartEntries);
        }

        private async Task GenerateStockValueChartData(IEnumerable<Wine> wines, IEnumerable<WineShops> wineShops)
        {
            var shopStockValues = wines.GroupBy(w => w.ShopId)
                                      .Select(g => new
                                      {
                                          ShopId = g.Key,
                                          TotalValue = g.Sum(w => w.WinePrice * w.Stock)
                                      })
                                      .Join(wineShops,
                                            sv => sv.ShopId,
                                            ws => ws.WineShopID,
                                            (sv, ws) => new { ws.WineShopName, sv.TotalValue })
                                      .OrderByDescending(x => x.TotalValue)
                                      .Take(10)
                                      .ToList();

            var chartEntries = new List<ChartEntry>();
            var colors = new[] {
                SKColor.Parse("#FF6B6B"), SKColor.Parse("#4ECDC4"), SKColor.Parse("#45B7D1"),
                SKColor.Parse("#96CEB4"), SKColor.Parse("#FFEAA7")
            };

            for (int i = 0; i < shopStockValues.Count; i++)
            {
                chartEntries.Add(new ChartEntry((float)shopStockValues[i].TotalValue)
                {
                    Label = shopStockValues[i].WineShopName,
                    ValueLabel = $"${shopStockValues[i].TotalValue:N0}",
                    Color = colors[i % colors.Length]
                });
            }

            StockValueChartData = new ObservableCollection<ChartEntry>(chartEntries);
        }

        private async Task GenerateAveragePriceChartData(IEnumerable<Wine> wines)
        {
            var brandAverages = wines.GroupBy(w => w.WineBrand)
                                    .Select(g => new
                                    {
                                        Brand = g.Key,
                                        AveragePrice = g.Average(w => w.WinePrice)
                                    })
                                    .OrderByDescending(x => x.AveragePrice)
                                    .Take(10)
                                    .ToList();

            var chartEntries = new List<ChartEntry>();

            for (int i = 0; i < brandAverages.Count; i++)
            {
                chartEntries.Add(new ChartEntry((float)brandAverages[i].AveragePrice)
                {
                    Label = brandAverages[i].Brand,
                    ValueLabel = $"${brandAverages[i].AveragePrice:N2}",
                    Color = SKColor.Parse("#45B7D1")
                });
            }

            AveragePriceChartData = new ObservableCollection<ChartEntry>(chartEntries);
        }

        private void GenerateSampleChartData()
        {
            
            var sampleColorData = new List<ChartEntry>
            {
                new ChartEntry(45) { Label = "Rosu", ValueLabel = "6", Color = SKColor.Parse("#FF6B6B") },
                new ChartEntry(32) { Label = "Alb", ValueLabel = "6", Color = SKColor.Parse("#4ECDC4") },
                new ChartEntry(18) { Label = "Rosé", ValueLabel = "5", Color = SKColor.Parse("#FFB6C1") }
            };
            WineColorChartData = new ObservableCollection<ChartEntry>(sampleColorData);

            
            var sampleStockData = new List<ChartEntry>
            {
                new ChartEntry(25000) { Label = "Casa Cu Vinuri", ValueLabel = "1,549.5 RON", Color = SKColor.Parse("#FF6B6B") },
                new ChartEntry(18500) { Label = "Bibliotheka", ValueLabel = "959 RON", Color = SKColor.Parse("#4ECDC4") },
                new ChartEntry(15200) { Label = "Enoteca de Savoya", ValueLabel = "1428 RON", Color = SKColor.Parse("#45B7D1") },
                new ChartEntry(12800) { Label = "Vinto Shop", ValueLabel = "1305 RON", Color = SKColor.Parse("#96CEB4") }
            };
            StockValueChartData = new ObservableCollection<ChartEntry>(sampleStockData);

            
            var samplePriceData = new List<ChartEntry>
            {
                new ChartEntry(85.50f) { Label = "sec", ValueLabel = "$376.92", Color = SKColor.Parse("#45B7D1") },
                new ChartEntry(72.30f) { Label = "brut", ValueLabel = "$492.00", Color = SKColor.Parse("#45B7D1") },
                new ChartEntry(58.75f) { Label = "demisec", ValueLabel = "$317.00", Color = SKColor.Parse("#45B7D1") },
                new ChartEntry(45.20f) { Label = "dulce", ValueLabel = "$123.25", Color = SKColor.Parse("#45B7D1") }
            };
            AveragePriceChartData = new ObservableCollection<ChartEntry>(samplePriceData);
        }

        private void UpdateStatistics()
        {
            if (Users == null)
            {
                TotalUsersCount = 0;
                AdminUsersCount = 0;
                RegularUsersCount = 0;
                return;
            }

            TotalUsersCount = Users.Count;
            AdminUsersCount = Users.Count(u => u.Role?.Equals("Admin", StringComparison.OrdinalIgnoreCase) == true);
            RegularUsersCount = Users.Count(u => u.Role?.Equals("User", StringComparison.OrdinalIgnoreCase) == true);
            OnlineUsersCount = Math.Max(1, OnlineUsersCount);
        }

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}