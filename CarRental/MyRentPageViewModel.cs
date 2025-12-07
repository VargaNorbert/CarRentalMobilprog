using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using Microsoft.Maui.ApplicationModel;
using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Threading.Tasks;

namespace CarRental
{
    public partial class MyRentPageViewModel : ObservableObject
    {
        private readonly IRentDatabase rentDb;

        public ObservableCollection<Rent> Rents { get; } = new();

        public MyRentPageViewModel(IRentDatabase rentDb)
        {
            this.rentDb = rentDb;
        }

        public async Task LoadRentsAsync()
        {
            try
            {
                var items = await rentDb.GetRentsAsync();
                Rents.Clear();
                if (items != null)
                {
                    foreach (var r in items)
                        Rents.Add(r);
                }
            }
            catch (Exception ex)
            {
                WeakReferenceMessenger.Default.Send($"Failed to load rents: {ex.Message}");
            }
        }

        [RelayCommand]
        private async Task RefreshAsync()
        {
            await LoadRentsAsync();
        }

        [RelayCommand]
        private async Task UpdateRentAsync(Rent rent)
        {
            if (rent is null)
                return;

            try
            {
                await Shell.Current.GoToAsync($"UpdateMyRentPage?rentId={rent.Id}");
            }
            catch (Exception ex)
            {
                WeakReferenceMessenger.Default.Send($"Navigation to update page failed: {ex.Message}");
            }
        }

        [RelayCommand]
        private async Task DeleteRentAsync(Rent rent)
        {
            if (rent is null)
                return;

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

                await rentDb.DeleteRentAsync(rent);
                Rents.Remove(rent);

                WeakReferenceMessenger.Default.Send("Rent deleted.");
            }
            catch (Exception ex)
            {
                WeakReferenceMessenger.Default.Send($"Failed to delete rent: {ex.Message}");
            }
        }

        [RelayCommand]
        private async Task ShareRentAsync(Rent rent)
        {
            if (rent is null)
                return;

            try
            {
                var carInfo = $"Car Id: {rent.CarId}";
                var renter = string.IsNullOrWhiteSpace(rent.RenterName) ? "Unknown renter" : rent.RenterName;
                var text = $"Booking for {renter}\n{carInfo}\nFrom: {rent.RentDate:d}\nTo: {rent.ReturnDate:d}\nTotal: {rent.TotalPrice:C}";

                var request = new ShareTextRequest
                {
                    Text = text,
                    Title = "Share booking"
                };

                await Share.RequestAsync(request);
            }
            catch (Exception ex)
            {
                WeakReferenceMessenger.Default.Send($"Failed to share booking: {ex.Message}");
            }
        }

        [RelayCommand]
        private async Task ReturnCar(Rent rent)
        {
            if (rent is null)
                return;

            var page = Application.Current?.MainPage;
            if (page == null)
            {
                WeakReferenceMessenger.Default.Send("Unable to start return flow (no active page).");
                return;
            }

            // Show informative popup and ask whether to proceed
            var info = "Take a picture of the car when you parked it on the spot.\n\n" +
                       "We need access to your camera to capture the photo.";
            var proceed = await page.DisplayAlert("Return car - Take photo", info, "Take photo", "Cancel");
            if (!proceed)
                return;

            try
            {
                // Request camera permission if not already granted
                var currentStatus = await Permissions.CheckStatusAsync<Permissions.Camera>();
                if (currentStatus != PermissionStatus.Granted)
                {
                    currentStatus = await Permissions.RequestAsync<Permissions.Camera>();
                }

                if (currentStatus != PermissionStatus.Granted)
                {
                    WeakReferenceMessenger.Default.Send("Camera permission is required to take a photo.");
                    return;
                }

                if (!MediaPicker.Default.IsCaptureSupported)
                {
                    WeakReferenceMessenger.Default.Send("Camera capture not supported on this device.");
                    return;
                }

                var photo = await MediaPicker.Default.CapturePhotoAsync();
                if (photo != null)
                {
                    string localPath = Path.Combine(FileSystem.Current.AppDataDirectory, photo.FileName);
                    if (!File.Exists(localPath))
                    {
                        using var stream = await photo.OpenReadAsync();
                        using var localFileStream = File.OpenWrite(localPath);
                        await stream.CopyToAsync(localFileStream);
                    }

                    // update in-memory model and persist immediately
                    rent.ReturnImageUrl = localPath;
                    rent.IsReturned = true;

                    try
                    {
                        await rentDb.UpdateRentAsync(rent);
                    }
                    catch (Exception ex)
                    {
                        WeakReferenceMessenger.Default.Send($"Failed to save return info: {ex.Message}");
                    }
                }
            }
            catch (FeatureNotSupportedException)
            {
                WeakReferenceMessenger.Default.Send("Camera feature not supported on this device.");
            }
            catch (Exception ex)
            {
                WeakReferenceMessenger.Default.Send($"Failed to capture photo: {ex.Message}");
            }
        }
    }
}
