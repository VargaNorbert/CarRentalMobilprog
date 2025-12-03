using System.Collections.Generic;

namespace CarRental;

public partial class RentPage : ContentPage, IQueryAttributable
{
    private readonly RentPageViewModel viewModel;

    public RentPage(RentPageViewModel viewModel)
    {
        InitializeComponent();
        this.viewModel = viewModel;
        BindingContext = viewModel;
    }

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue("carId", out var value) && value is string s && int.TryParse(s, out var carId))
        {
            _ = viewModel.LoadCarAsync(carId);
        }
    }
}