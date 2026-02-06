using VinSiPlec.ViewModels;

namespace VinSiPlec.Views;

public partial class WineShopsPage : ContentPage
{
    public WineShopsPage(WineShopsViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}