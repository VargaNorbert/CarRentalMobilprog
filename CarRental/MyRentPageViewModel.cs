using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using Microsoft.Maui.Controls;
using System;
using System.Collections.ObjectModel;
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
                // navigate to UpdateMyRentPage and pass rent id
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
                // ask user for confirmation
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

                // remove from collection so UI updates immediately
                Rents.Remove(rent);

                WeakReferenceMessenger.Default.Send("Rent deleted.");
            }
            catch (Exception ex)
            {
                WeakReferenceMessenger.Default.Send($"Failed to delete rent: {ex.Message}");
            }
        }
    }
}
