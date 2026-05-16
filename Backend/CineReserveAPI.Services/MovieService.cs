using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using CineReserveAPI.DAL;
using CineReserveAPI.Models;

namespace CineReserveAPI.Services
{
    public class MovieService
    {
        private readonly AppDbContext _context;

        public MovieService(AppDbContext context)
        {
            _context = context;
        }

        public List<Movie> GetMovies()
        {
            return _context.Movies.ToList();
        }

        public Movie AddMovie(Movie movie)
        {
            _context.Movies.Add(movie);

            _context.SaveChanges();

            return movie;
        }
    }
}
