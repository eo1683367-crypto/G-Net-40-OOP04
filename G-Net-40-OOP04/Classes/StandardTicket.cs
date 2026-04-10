using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace G_Net_40_OOP04.Classes
{

   // 2. In each child class, provide its own version of PrintTicket():
   // a.StandardTicket — prints the base ticket info and the SeatNumber.

    internal class StandardTicket : Ticket
    {
        #region Property
        public string SeatNumber { get; set; }
        #endregion
        #region Consructor
        public StandardTicket(string movieName, decimal price, string seatNumber) : base(movieName, price)
        {
            SeatNumber = seatNumber;
        }
        #endregion

        
        public override string PrintTicket()
        {
            return base.PrintTicket() + $"| Seat: {SeatNumber}"; ;
        }
    }
}
