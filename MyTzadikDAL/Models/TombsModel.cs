using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyTzadikDAL.Models
{
    public class TombsModel
    {
        public int TombId { get; set; }
        public string TombName { get; set; }
        public string TombDesc { get; set; }
        public int TombStatus { get; set; }
        public Coordinate Location { get; set; }
    }
}
