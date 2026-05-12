using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using BusService.DTOs;
using BusService.Models;
using BusService.Repositories;

namespace BusService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BusController : ControllerBase
    {
        private readonly IBusRepository _busRepository;

        // Constructor (Dependency Injection)
        public BusController(IBusRepository busRepository)
        {
            _busRepository = busRepository;
        }

        // =========================================
        // 🔐 ADMIN ONLY → ADD BUS
        // =========================================
        [Authorize(Roles = "Admin")]
        [HttpPost("add")]
        public async Task<IActionResult> AddBus([FromBody] BusDto dto)
        {
            // Convert DTO → Model
            var bus = new Bus
            {
                BusName = dto.BusName,
                FromCity = dto.FromCity,
                ToCity = dto.ToCity,
                TotalSeats = dto.TotalSeats
            };

            await _busRepository.AddBusAsync(bus);

            return Ok("Bus added successfully");
        }

        // =========================================
        // 🔐 USER + ADMIN → GET ALL BUSES
        // =========================================
        [Authorize]
        [HttpGet("all")]
        public async Task<IActionResult> GetAllBuses()
        {
            var buses = await _busRepository.GetAllBusesAsync();

            return Ok(buses);
        }

        // =========================================
        // 🔐 USER + ADMIN → SEARCH BUSES
        // =========================================
        [Authorize]
        [HttpGet("search")]
        public async Task<IActionResult> SearchBuses(string fromCity, string toCity)
        {
            var buses = await _busRepository.SearchBusesAsync(fromCity, toCity);

            return Ok(buses);
        }

        // =========================================
        // 🔐 ADMIN ONLY → UPDATE BUS
        // =========================================
        [Authorize(Roles = "Admin")]
        [HttpPut("update/{id}")]
        public async Task<IActionResult> UpdateBus(int id, [FromBody] BusDto dto)
        {
            var bus = await _busRepository.GetBusByIdAsync(id);

            if (bus == null)
                return NotFound("Bus not found");

            // Update values
            bus.BusName = dto.BusName;
            bus.FromCity = dto.FromCity;
            bus.ToCity = dto.ToCity;
            bus.TotalSeats = dto.TotalSeats;

            await _busRepository.UpdateBusAsync(bus);

            return Ok("Bus updated successfully");
        }

        // =========================================
        // 🔐 ADMIN ONLY → DELETE BUS
        // =========================================
        [Authorize(Roles = "Admin")]
        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> DeleteBus(int id)
        {
            await _busRepository.DeleteBusAsync(id);

            return Ok("Bus deleted successfully");
        }
    }
}