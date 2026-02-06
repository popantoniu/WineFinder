using VinSiPlec.Services;
using System.IO;
using VinSiPlec.Models;
using VinSiPlec.Views;


namespace VinSiPlec
{
    public partial class App : Application
    {
        public static DatabaseService Database { get; private set; }
        public static User CurrentUser { get;  set; }
        public App()
        {
            InitializeComponent();

            string dbPath = Path.Combine(FileSystem.AppDataDirectory, "app.db");
            Database = new DatabaseService(dbPath);

            // Set initial Page

            Task.Run(async () =>
            {
                await Database.InsertSampleDataAsync();
                await Database.CreateDefaultAdminAsync(); // Create admin user
            });

            //MainPage = new NavigationPage(new LoginPage());
            MainPage = new AppShell();

        }
    }
}
