using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarRental
{
    public interface IRentDatabase
    {
        Task<List<Rent>> GetRentsAsync();
        Task<Rent> GetRentAsync(int id);
        Task UpdateRentAsync(Rent rent);
        Task DeleteRentAsync(Rent rent);
        Task InsertRentAsync(Rent rent);
        Task<List<Rent>> GetOverlappingRentsAsync(int carId, DateTime start, DateTime end);
    }
}
