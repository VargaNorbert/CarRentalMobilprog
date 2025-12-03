using CommunityToolkit.Mvvm.ComponentModel;
using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarRental
{
    public partial class Rent : ObservableObject
    {
        [ObservableProperty]
        [property: PrimaryKey]
        [property: AutoIncrement]
        int id;

        [ObservableProperty]
        [property: Indexed]
        int carId;

        [ObservableProperty]
        string renterName;

        [ObservableProperty]
        DateTime rentDate;

        [ObservableProperty]
        DateTime returnDate;

        [ObservableProperty]
        string returnImageUrl;

        [ObservableProperty]
        decimal totalPrice;

        [ObservableProperty]
        bool isReturned;
    }
}
