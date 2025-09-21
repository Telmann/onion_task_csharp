using RoomApi.Domain.Models;
using RoomApi.Domain.Models.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RoomApi.Applications.DTOs
{
    public class RoomResponseDTO // response dto
    {
        public RoomClass RoomClass { get; set; }
        public int RoomNumber { get; set; }
        public decimal RoomPrice { get; set; }
        public string RoomDescription { get; set; } = default!;
    }
}
