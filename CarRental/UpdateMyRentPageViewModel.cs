using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using System;
using System.Threading.Tasks;
using System.Linq;

namespace CarRental
{
    public partial class UpdateMyRentPageViewModel : ObservableObject
    {
        readonly ICarDatabase carDb;
        readonly IRentDatabase rentDb;
        Rent? loadedRent;

        public UpdateMyRentPageViewModel(ICarDatabase carDb, IRentDatabase rentDb)
        {
            this.carDb = carDb;
            this.rentDb = rentDb;
        }

        [ObservableProperty]
        int id;

        [ObservableProperty]
        int carId;

        [ObservableProperty]
        string? carBrand;

        [ObservableProperty]
        string? carImageUrl;

        [ObservableProperty]
        string? renterName;

        [ObservableProperty]
        DateTime rentDate = DateTime.Today;

        [ObservableProperty]
        DateTime returnDate = DateTime.Today.AddDays(1);

        [ObservableProperty]
        bool isReturned;

        [ObservableProperty]
        decimal totalPrice;

        // New property to expose the return photo path to the UI
        [ObservableProperty]
        string? returnImageUrl;

        public async Task LoadRentAsync(int rentId)
        {
            var r = await rentDb.GetRentAsync(rentId);
            if (r == null)
            {
                WeakReferenceMessenger.Default.Send("Rent not found.");
                return;
            }

            loadedRent = r;
            Id = r.Id;
            CarId = r.CarId;
            RenterName = r.RenterName;
            RentDate = r.RentDate;
            ReturnDate = r.ReturnDate;
            IsReturned = r.IsReturned;
            TotalPrice = r.TotalPrice;
            ReturnImageUrl = r.ReturnImageUrl; // populate return photo

            var car = await carDb.GetCarAsync(r.CarId);
            if (car != null)
            {
                CarBrand = car.Brand;
                CarImageUrl = car.ImageUrl;
            }

            await CalculateTotalAsync();
        }

        partial void OnRentDateChanged(DateTime value) => _ = CalculateTotalAsync();
        partial void OnReturnDateChanged(DateTime value) => _ = CalculateTotalAsync();

        async Task CalculateTotalAsync()
        {
            if (CarId == 0)
            {
                TotalPrice = 0;
                return;
            }

            var car = await carDb.GetCarAsync(CarId);
            decimal daily = car?.DailyRentPrice ?? 0m;

            var days = (ReturnDate - RentDate).Days;
            if (days < 1) days = 1;
            TotalPrice = daily * days;
        }

        [RelayCommand]
        public async Task SaveAsync()
        {
            if (loadedRent == null)
            {
                WeakReferenceMessenger.Default.Send("No rent loaded.");
                return;
            }

            if (string.IsNullOrWhiteSpace(RenterName))
            {
                WeakReferenceMessenger.Default.Send("Please enter renter name.");
                return;
            }

            try
            {
                // Check overlapping rents but ignore the current rent record
                var overlaps = await rentDb.GetOverlappingRentsAsync(CarId, RentDate.Date, ReturnDate.Date);
                if (overlaps != null && overlaps.Any(r => r.Id != loadedRent.Id))
                {
                    WeakReferenceMessenger.Default.Send("Another booking exists for the selected period. Update not allowed.");
                    return;
                }

                loadedRent.RenterName = RenterName!;
                loadedRent.RentDate = RentDate;
                loadedRent.ReturnDate = ReturnDate;
                loadedRent.IsReturned = IsReturned;
                loadedRent.TotalPrice = TotalPrice;
                // persist any return photo path edited elsewhere (if applicable)
                loadedRent.ReturnImageUrl = ReturnImageUrl;

                await rentDb.UpdateRentAsync(loadedRent);

                if (IsReturned)
                {
                    var car = await carDb.GetCarAsync(CarId);
                    if (car != null && !car.IsAvailable)
                    {
                        car.IsAvailable = true;
                        await carDb.UpdateCarAsync(car);
                    }
                }

                WeakReferenceMessenger.Default.Send("Rent updated.");
                await Shell.Current.GoToAsync("..");
            }
            catch (Exception ex)
            {
                WeakReferenceMessenger.Default.Send($"Failed to save rent: {ex.Message}");
            }
        }

        [RelayCommand]
        public async Task DeleteAsync()
        {
            if (loadedRent == null)
            {
                WeakReferenceMessenger.Default.Send("No rent loaded.");
                return;
            }

            try
            {
                var page = Application.Current?.MainPage;
                if (page == null)
                {
                    WeakReferenceMessenger.Default.Send("Unable to confirm delete (no active page).");
                    return;
                }

                var confirm = await page.DisplayAlert("Delete rent", "Are you sure you want to delete this rent?", "Yes", "No");
                if (!confirm)
                    return;

                await rentDb.DeleteRentAsync(loadedRent);

                // If the rent wasn't returned, free the car
                var car = await carDb.GetCarAsync(loadedRent.CarId);
                if (car != null && !car.IsAvailable)
                {
                    car.IsAvailable = true;
                    await carDb.UpdateCarAsync(car);
                }

                WeakReferenceMessenger.Default.Send("Rent deleted.");
                await Shell.Current.GoToAsync("..");
            }
            catch (Exception ex)
            {
                WeakReferenceMessenger.Default.Send($"Failed to delete rent: {ex.Message}");
            }
        }
    }
}
