using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using CineReserveAPI.DAL;
using CineReserveAPI.DTOs;
using CineReserveAPI.Models;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace CineReserveAPI.Services
{
    public class BookingService
    {
        private readonly AppDbContext _context;

        public BookingService(AppDbContext context)
        {
            _context = context;
        }

        public object BookSeats(
            int userId,
            BookingRequestDto dto)
        {
            using var transaction =
                _context.Database.BeginTransaction(
                    IsolationLevel.Serializable);

            var user = _context.Users
                .FirstOrDefault(x => x.UserId == userId);

            var show = _context.Showtimes
                .FirstOrDefault(x =>
                    x.ShowtimeId == dto.ShowtimeId);

            if (user == null || show == null)
                throw new Exception("Invalid Booking");

            decimal totalAmount = 0;

            foreach (var seat in dto.Seats)
            {
                bool alreadyBooked =
                    _context.TicketDetails.Any(x =>
                        x.ShowtimeId == dto.ShowtimeId &&
                        x.RowNumber == seat.RowNumber &&
                        x.SeatNumber == seat.SeatNumber);

                if (alreadyBooked)
                    throw new Exception(
                        $"Seat {seat.RowNumber}-{seat.SeatNumber} Already Reserved");

                decimal seatPrice =
                    seat.RowNumber.CompareTo("E") >= 0
                    ? 300
                    : 200;

                totalAmount += seatPrice;
            }

            if (user.CreditBalance < totalAmount)
                throw new Exception("Insufficient Balance");

            user.CreditBalance -= totalAmount;

            string bookingRef =
                "BOOK-" + Guid.NewGuid()
                .ToString()
                .Substring(0, 8)
                .ToUpper();

            Booking booking = new Booking
            {
                UserId = userId,
                ShowtimeId = dto.ShowtimeId,
                TotalAmount = totalAmount,
                BookingReference = bookingRef
            };

            _context.Bookings.Add(booking);

            _context.SaveChanges();

            foreach (var seat in dto.Seats)
            {
                decimal seatPrice =
                    seat.RowNumber.CompareTo("E") >= 0
                    ? 300
                    : 200;

                TicketDetail ticket = new TicketDetail
                {
                    BookingId = booking.BookingId,
                    ShowtimeId = dto.ShowtimeId,
                    RowNumber = seat.RowNumber,
                    SeatNumber = seat.SeatNumber,
                    Price = seatPrice
                };

                _context.TicketDetails.Add(ticket);
            }

            _context.SaveChanges();

            transaction.Commit();

            return new
            {
                Message = "Booking Successful",
                BookingReference = bookingRef,
                TotalAmount = totalAmount
            };
        }
    }
}