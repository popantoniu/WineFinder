using CommunityToolkit.Maui.Views;
using Microsoft.Maui.Controls;
using VinSiPlec.ViewModel;
using VinSiPlec.ViewModels;

namespace VinSiPlec.Views
{
    public partial class EditWinePopup : ContentPage
    {
        public EditWinePopup(EditWineViewModel viewModel)
        {
            InitializeComponent();
            BindingContext = viewModel;
        }
    }
}