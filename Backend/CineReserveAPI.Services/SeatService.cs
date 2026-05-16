using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using CineReserveAPI.DAL;
using CineReserveAPI.Models;

namespace CineReserveAPI.Services
{
    public class SeatService
    {
        private readonly AppDbContext _context;

        public SeatService(AppDbContext context)
        {
            _context = context;
        }

        public void GenerateSeats()
        {
            if (_context.Seats.Any())
                return;

            List<Seat> seats = new List<Seat>();

            char[] rows = { 'A', 'B', 'C', 'D', 'E', 'F', 'G', 'H' };

            foreach (char row in rows)
            {
                for (int i = 1; i <= 10; i++)
                {
                    seats.Add(new Seat
                    {
                        RowNumber = row.ToString(),
                        SeatNumber = i,
                        SeatType = row >= 'E' ? "VIP" : "Regular"
                    });
                }
            }

            _context.Seats.AddRange(seats);

            _context.SaveChanges();
        }

        public List<object> GetSeatsByShow(int showtimeId)
        {
            var bookedSeats = _context.TicketDetails
                .Where(x => x.ShowtimeId == showtimeId)
                .Select(x => new
                {
                    x.RowNumber,
                    x.SeatNumber
                })
                .ToList();

            var result = _context.Seats
                .ToList()
                .Select(seat => new
                {
                    seat.RowNumber,
                    seat.SeatNumber,
                    seat.SeatType,

                    IsBooked = bookedSeats.Any(x =>
                        x.RowNumber == seat.RowNumber &&
                        x.SeatNumber == seat.SeatNumber)
                });

            return result.Cast<object>().ToList();
        }
    }
}