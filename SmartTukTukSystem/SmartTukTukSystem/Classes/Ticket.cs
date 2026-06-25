using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace SmartTukTukSystem.Classes
{
    public class Ticket
    {
        public int TicketID { get; set; }
        public int VehicleID { get; set; }
        public int MechanicID { get; set; }
        public string BreakdownLocation { get; set; }
        public string Status { get; set; }
        public DateTime DateReported { get; set; }
    }
}
