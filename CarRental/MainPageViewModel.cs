using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using System.Collections.ObjectModel;
using System.Data;

namespace CarRental
{
    public partial class MainPageViewModel : ObservableObject
    {
        private readonly ICarDatabase carDatabase;

        public ObservableCollection<Car> Cars { get; } = new();

        public MainPageViewModel(ICarDatabase carDatabase)
        {
            this.carDatabase = carDatabase;
        }
            
        public async Task InitializeAsync()
        {
            try
            {
                var items = await carDatabase.GetCarsAsync();

                if ((items == null || items.Count == 0) && carDatabase is SQLiteCarRentalDatabase sqlDb)
                {
                    await sqlDb.SeedSampleCarsAsync();
                    items = await carDatabase.GetCarsAsync();
                }

                Cars.Clear();
                if (items != null)
                {
                    foreach (var c in items)
                        Cars.Add(c);
                }
            }
            catch (Exception ex)
            {
                WeakReferenceMessenger.Default.Send($"Failed to load cars: {ex.Message}");
            }
        }

        [RelayCommand]
        private async Task RentAsync(Car car)
        {
            if (car is null)
                return;

            try
            {
                await Shell.Current.GoToAsync($"RentPage?carId={car.Id}");
            }
            catch
            {
                WeakReferenceMessenger.Default.Send("Navigation to RentPage failed.");
            }
        }
    }
}
