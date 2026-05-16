using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CineReserveAPI.DTOs
{
    public class BookingRequestDto
    {
        public int ShowtimeId { get; set; }

        public List<SeatSelectionDto> Seats { get; set; }
    }
}
