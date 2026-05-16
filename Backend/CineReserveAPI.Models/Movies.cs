using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CineReserveAPI.Models
{
    public class Movie
    {
        public int MovieId { get; set; }

        public string Title { get; set; }

        public int Duration { get; set; }

        public string Language { get; set; }

        public string PosterUrl { get; set; }
    }
}