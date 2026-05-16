using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.ComponentModel.DataAnnotations.Schema;

namespace CineReserveAPI.Models
{
    public class Booking
    {
        public int BookingId { get; set; }

        public int UserId { get; set; }

        public int ShowtimeId { get; set; }

        [ForeignKey("UserId")]
        public User User { get; set; }

        [ForeignKey("ShowtimeId")]
        public Showtime Showtime { get; set; }

        public decimal TotalAmount { get; set; }

        public string BookingReference { get; set; }

        public DateTime BookingTime { get; set; } = DateTime.Now;
    }
}