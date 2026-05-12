using BusService.Data;
using BusService.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace BusService.Repositories
{
    public class BusRepository : IBusRepository
    {
        private readonly AppDbContext _context;

        public BusRepository(AppDbContext context)
        {
            _context = context;
        }

        // ADD BUS
        public async Task AddBusAsync(Bus bus)
        {
            _context.Buses.Add(bus);
            await _context.SaveChangesAsync();
        }

        // GET ALL BUSES
        public async Task<List<Bus>> GetAllBusesAsync()
        {
            return await _context.Buses.ToListAsync();
        }

        // GET BUS BY ID
        public async Task<Bus?> GetBusByIdAsync(int id)
        {
            return await _context.Buses.FindAsync(id);
        }

        // UPDATE BUS
        public async Task UpdateBusAsync(Bus bus)
        {
            _context.Buses.Update(bus);
            await _context.SaveChangesAsync();
        }

        // DELETE BUS
        public async Task DeleteBusAsync(int id)
        {
            var bus = await _context.Buses.FindAsync(id);

            if (bus != null)
            {
                _context.Buses.Remove(bus);
                await _context.SaveChangesAsync();
            }
        }

        // SEARCH BUS
        public async Task<List<Bus>> SearchBusesAsync(string fromCity, string toCity)
        {
            return await _context.Buses
                .Where(b => b.FromCity == fromCity && b.ToCity == toCity)
                .ToListAsync();
        }
    }
}