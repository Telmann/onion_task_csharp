using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RoomApi.Applications.DTOs
{
    public class BookingCreateRequestDTO // req dto
    {
        public int RoomNumber { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime EndsOn { get; set; }
    }
}
