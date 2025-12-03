using CommunityToolkit.Mvvm.Messaging;

namespace CarRental;

public partial class MyRentPage : ContentPage
{
    private readonly MyRentPageViewModel viewModel;
    public MyRentPage(MyRentPageViewModel viewModel)
    {
        InitializeComponent();
        this.viewModel = viewModel;
        BindingContext = viewModel;

        WeakReferenceMessenger.Default.Register<string>(this, async (r, m) =>
        {
            await DisplayAlert("Info", m, "OK");
        });
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await viewModel.LoadRentsAsync();
    }
}