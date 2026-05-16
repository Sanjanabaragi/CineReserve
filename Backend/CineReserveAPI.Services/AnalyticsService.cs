using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using CineReserveAPI.DAL;
using CineReserveAPI.DTOs;
using Microsoft.EntityFrameworkCore;

namespace CineReserveAPI.Services
{
    public class AnalyticsService
    {
        private readonly AppDbContext _context;

        public AnalyticsService(AppDbContext context)
        {
            _context = context;
        }

        public List<MovieAnalyticsDto> GetAnalytics(
            int movieId)
        {
            return _context.MovieAnalytics
                .FromSqlRaw(
                    "EXEC GetMovieAnalytics @p0",
                    movieId)
                .ToList();
        }
    }
}