using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyTzadikDAL.Models
{
    public class HistoryModel
    {        
        public decimal? Longitude { get; set; }
        public decimal? Latitude { get; set; }
        public DateTime UpdateTime { get; set; }
        public int TombId { get; set; }
        public int UserId { get; set; }
    }
}
