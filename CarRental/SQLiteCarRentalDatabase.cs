using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.ConstrainedExecution;
using System.Text;
using System.Threading.Tasks;

namespace CarRental
{
    public class SQLiteCarRentalDatabase : ICarDatabase, IRentDatabase
    {
        SQLite.SQLiteOpenFlags Flags =
        SQLite.SQLiteOpenFlags.ReadWrite |
        SQLite.SQLiteOpenFlags.Create;

        string databasePath =
            Path.Combine(FileSystem.Current.AppDataDirectory, "cars.db3");

        SQLiteAsyncConnection database;

        public SQLiteCarRentalDatabase()
        {
            database=new SQLiteAsyncConnection(databasePath, Flags);
            database.CreateTableAsync<Car>().Wait();
            database.CreateTableAsync<Rent>().Wait();
        }

        public async Task SeedSampleCarsAsync()
        {
            var sampleCars = new List<Car>
            {
                new Car { LicensePlateNumber = "ABC-123", Brand = "Audi TT", Seat = 3, ImageUrl = "audi.png", IsAvailable = true, DailyRentPrice = 50000 },
                new Car { LicensePlateNumber = "DEF-456", Brand = "BMW M4", Seat = 5, ImageUrl = "bmw.png", IsAvailable = true, DailyRentPrice = 40000 },
                new Car { LicensePlateNumber = "GHI-789", Brand = "Mercedes Benz CLA220d", Seat = 5, ImageUrl = "Mercedes.jpg", IsAvailable = true, DailyRentPrice = 52000 }
            };

            foreach (var sample in sampleCars)
            {
                var existing = await database.Table<Car>()
                                             .Where(c => c.LicensePlateNumber == sample.LicensePlateNumber)
                                             .FirstOrDefaultAsync();

                if (existing == null)
                {
                    await database.InsertAsync(sample);
                }
                else
                {
                    existing.Brand = sample.Brand;
                    existing.Seat = sample.Seat;
                    existing.ImageUrl = sample.ImageUrl;
                    existing.IsAvailable = sample.IsAvailable;
                    existing.DailyRentPrice = sample.DailyRentPrice;
                    await database.UpdateAsync(existing);
                }
            }
        }
        public async Task ClearCarsAsync()
        {
            await database.DeleteAllAsync<Car>();
        }

        public async Task DeleteRentAsync(Rent rent)
        {
            await database.DeleteAsync(rent);
        }

        public async Task<Car> GetCarAsync(int id)
        {
            return await database.Table<Car>().Where(i => i.Id == id).FirstOrDefaultAsync();
        }

        public async Task<List<Car>> GetCarsAsync()
        {
            return await database.Table<Car>().ToListAsync();
        }

        public async Task<Rent> GetRentAsync(int id)
        {
            return await database.Table<Rent>().Where(i => i.Id == id).FirstOrDefaultAsync();
        }

        public async Task<List<Rent>> GetRentsAsync()
        {
            return await database.Table<Rent>().ToListAsync();
        }

        public async Task UpdateCarAsync(Car car)
        {
            await database.UpdateAsync(car);
        }

        public async Task UpdateRentAsync(Rent rent)
        {
            await database.UpdateAsync(rent);
        }
        public async Task InsertRentAsync(Rent rent)
        {
            await database.InsertAsync(rent);
        }

        public async Task<List<Rent>> GetOverlappingRentsAsync(int carId, DateTime start, DateTime end)
        {
            // overlap: existing.ReturnDate >= start && existing.RentDate <= end
            // exclude rents already returned (IsReturned == true)
            return await database.Table<Rent>()
                .Where(r => r.CarId == carId && r.IsReturned == false && r.ReturnDate >= start && r.RentDate <= end)
                .ToListAsync();
        }
    }
}
