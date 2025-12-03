using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using System;
using System.Threading.Tasks;

namespace CarRental
{
    public partial class RentPageViewModel : ObservableObject
    {
        private readonly ICarDatabase carDb;
        private readonly IRentDatabase rentDb;

        public RentPageViewModel(ICarDatabase carDb, IRentDatabase rentDb)
        {
            this.carDb = carDb;
            this.rentDb = rentDb;
        }

        [ObservableProperty]
        Car car;

        [ObservableProperty]
        string renterName;

        [ObservableProperty]
        DateTime rentDate = DateTime.Today;

        [ObservableProperty]
        DateTime returnDate = DateTime.Today.AddDays(1);

        [ObservableProperty]
        decimal totalPrice;

        public async Task LoadCarAsync(int carId)
        {
            Car = await carDb.GetCarAsync(carId);
            CalculateTotal();
        }

        partial void OnRentDateChanged(DateTime value)
        {
            // ensure rent date is not before today
            if (value < DateTime.Today)
            {
                RentDate = DateTime.Today;
                return; // RentDate setter will re-invoke this method with corrected value
            }

            // ensure return date is at least the rent date
            if (ReturnDate < RentDate)
            {
                ReturnDate = RentDate.AddDays(1);
            }

            CalculateTotal();
        }

        partial void OnReturnDateChanged(DateTime value)
        {
            // ensure return date never falls before rent date
            if (value < RentDate)
            {
                ReturnDate = RentDate.AddDays(1);
                return;
            }

            CalculateTotal();
        }

        void CalculateTotal()
        {
            if (Car == null)
            {
                TotalPrice = 0;
                return;
            }

            var days = (ReturnDate - RentDate).Days;
            if (days < 1) days = 1;
            TotalPrice = Car.DailyRentPrice * days;
        }

        // modify SaveRentAsync to check for overlapping rents before inserting
        [RelayCommand]
        public async Task SaveRentAsync()
        {
            if (Car == null)
            {
                WeakReferenceMessenger.Default.Send("No car selected.");
                return;
            }

            if (string.IsNullOrWhiteSpace(RenterName))
            {
                WeakReferenceMessenger.Default.Send("Please enter renter name.");
                return;
            }

            try
            {
                // check for overlapping bookings
                var overlaps = await rentDb.GetOverlappingRentsAsync(Car.Id, RentDate.Date, ReturnDate.Date);
                if (overlaps != null && overlaps.Count > 0)
                {
                    WeakReferenceMessenger.Default.Send("This car is already booked for the selected period.");
                    return;
                }

                var rent = new Rent
                {
                    CarId = Car.Id,
                    RenterName = RenterName,
                    RentDate = RentDate,
                    ReturnDate = ReturnDate,
                    TotalPrice = TotalPrice,
                    IsReturned = false
                };

                await rentDb.InsertRentAsync(rent);

                Car.IsAvailable = false;
                await carDb.UpdateCarAsync(Car);

                WeakReferenceMessenger.Default.Send("Rent saved.");
                await Shell.Current.GoToAsync("..");
            }
            catch (Exception ex)
            {
                WeakReferenceMessenger.Default.Send($"Failed to save rent: {ex.Message}");
            }
        }
    }
}
