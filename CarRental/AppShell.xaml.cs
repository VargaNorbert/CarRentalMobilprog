using Microsoft.Maui.Controls;

namespace CarRental;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();

        Routing.RegisterRoute(nameof(UpdateMyRentPage), typeof(UpdateMyRentPage));
        Routing.RegisterRoute(nameof(RentPage), typeof(RentPage));
    }
}
