using ScrollViewBug.ViewModels;

namespace ScrollViewBug;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
        BindingContext = new MainPageViewModel();
    }
}
