using Microsoft.Extensions.DependencyInjection;
using Microsoft.Maui.Hosting;
using System.Collections.Generic;

namespace CarRental;

public partial class UpdateMyRentPage : ContentPage, IQueryAttributable
{
    readonly UpdateMyRentPageViewModel viewModel;

    public UpdateMyRentPage(UpdateMyRentPageViewModel viewModel)
    {
        InitializeComponent();
        this.viewModel = viewModel ?? throw new ArgumentNullException(nameof(viewModel));
        BindingContext = viewModel;
    }

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue("rentId", out var value) && value is string s && int.TryParse(s, out var rentId))
        {
            _ = viewModel.LoadRentAsync(rentId);
        }
    }
}