using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using CineReserveAPI.DAL;
using CineReserveAPI.DTOs;
using CineReserveAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace CineReserveAPI.Services
{
    public class ShowtimeService
    {
        private readonly AppDbContext _context;

        public ShowtimeService(AppDbContext context)
        {
            _context = context;
        }

        public List<Showtime> GetShows()
        {
            return _context.Showtimes
                .Include(x => x.Movie)
                .ToList();
        }

        public Showtime AddShow(CreateShowDto dto)
        {
            var show = new Showtime
            {
                MovieId = dto.MovieId,
                ShowDate = dto.ShowDate,
                HallName = dto.HallName,
                BasePrice = dto.BasePrice
            };

            _context.Showtimes.Add(show);

            _context.SaveChanges();

            return show;
        }
    }
}
