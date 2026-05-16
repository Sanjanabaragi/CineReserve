using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CineReserveAPI.DTOs
{
    public class MovieAnalyticsDto
    {
        public string Title { get; set; }

        public int TicketsSold { get; set; }

        public decimal TotalRevenue { get; set; }

        public double OccupancyPercentage { get; set; }
    }
}