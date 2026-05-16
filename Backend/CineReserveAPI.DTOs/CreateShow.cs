using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CineReserveAPI.DTOs
{
    public class CreateShowDto
    {
        public int MovieId { get; set; }

        public DateTime ShowDate { get; set; }

        public string HallName { get; set; }

        public decimal BasePrice { get; set; }
    }
}
