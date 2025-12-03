using CommunityToolkit.Mvvm.ComponentModel;
using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarRental
{
    public partial class Car : ObservableObject
    {
        [ObservableProperty]
        [property: PrimaryKey]
        [property: AutoIncrement]
        int id;

        [ObservableProperty]
        [property: Indexed]
        string licensePlateNumber;

        [ObservableProperty]
        string brand;

        [ObservableProperty]
        int seat;

        [ObservableProperty]
        string imageUrl;

        [ObservableProperty]
        bool isAvailable = true;

        [ObservableProperty]
        decimal dailyRentPrice;
    }
}
