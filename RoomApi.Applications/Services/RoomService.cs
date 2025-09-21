using Microsoft.EntityFrameworkCore;
using RoomApi.Applications.DTOs;
using RoomApi.Applications.Interfaces;
using RoomApi.Domain.Models;
using RoomApi.Infrastructure.DataBase;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RoomApi.Applications.Services
{
    public class RoomService : IRoomService
    {
        private readonly AppDbContext _context;
        public RoomService(AppDbContext context)
        {
            _context = context;
        }
        public async Task<Room> CreateRoomAsync(RoomCreateRequestDTO RoomDTO)
        {
            var room = await _context.Rooms.FirstOrDefaultAsync(x => x.RoomNumber == RoomDTO.RoomNumber);
            if (room != null)
                throw new NotImplementedException();

            var newRoom = new Room()
            {
                RoomNumber = RoomDTO.RoomNumber,
                RoomPrice = RoomDTO.RoomPrice,
                RoomDescription = RoomDTO.RoomDescription
            };

            _context.Rooms.Add(newRoom);
            await _context.SaveChangesAsync();

            return newRoom;

        }

        public async Task DeleteRoomByIdAsync(int RoomNumber)
        {
            var room = await _context.Rooms.FirstOrDefaultAsync(x => x.RoomNumber == RoomNumber);

            if (room == null)
                throw new NotImplementedException();

            _context.Rooms.Remove(room);
            await _context.SaveChangesAsync();

        }

        public async Task<ICollection<RoomResponseDTO>> GetAllRoomsAsync()
        {
            var rooms = await _context.Rooms
                .Select(x => new RoomResponseDTO
                {
                    RoomClass = x.RoomClass,
                    RoomPrice = x.RoomPrice,
                    RoomDescription = x.RoomDescription,
                    RoomNumber = x.RoomNumber

                }).ToListAsync();

            return rooms;
        }
    }
}
