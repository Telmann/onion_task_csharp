using RoomApi.Domain.Models.Enums;


namespace RoomApi.Applications.DTOs
{
    public class RoomCreateRequestDTO // req dto
    {
        public RoomClass RoomClass { get; set; }
        public int RoomPrice { get; set; }
        public string RoomDescription { get; set; } = default!;
        public int RoomNumber { get; set; }
    }
}
