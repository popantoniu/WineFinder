using VinSiPlec.Views;

namespace VinSiPlec
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            // Register routes for navigation
            Routing.RegisterRoute("register", typeof(VinSiPlec.Views.RegisterPage));
            Routing.RegisterRoute("main", typeof(HomePage));
            Routing.RegisterRoute("admin", typeof(AdminPage));  
        }
    }
}
