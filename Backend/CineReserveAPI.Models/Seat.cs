using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CineReserveAPI.Models
{
    public class Seat
    {
        public int SeatId { get; set; }

        public string RowNumber { get; set; }

        public int SeatNumber { get; set; }

        public string SeatType { get; set; }
    }
}