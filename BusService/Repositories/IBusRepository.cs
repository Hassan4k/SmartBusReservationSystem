using BusService.Models;

namespace BusService.Repositories
{
    public interface IBusRepository
    {
        Task AddBusAsync(Bus bus);

        Task<List<Bus>> GetAllBusesAsync();
        Task<Bus?> GetBusByIdAsync(int id);

        Task UpdateBusAsync(Bus bus);

        Task DeleteBusAsync(int id);

        Task<List<Bus>> SearchBusesAsync(string fromCity, string toCity);
    }
}