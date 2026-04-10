using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace G_Net_40_OOP04.Classes
{
    //  2. In each child class, provide its own version of PrintTicket():
    //  c. IMAXTicket — prints the base ticket info and whether it is 3D.

    internal class IMAXTicket : Ticket
    {


        #region Proterty
        public bool Is3D { get; set; }

        public decimal FinalPrice => Is3D ? Price + 30 : Price;

        public decimal FinalPriceAfterTax => FinalPrice * 1.14m;
        #endregion

        #region Constructor
        public IMAXTicket(string movieName, decimal price, bool is3D) : base(movieName, price)
        {
            Is3D = is3D;
        }
        #endregion


        public override string PrintTicket()
        {
            return $"Ticket #{TicketId} | {MovieName} | Price: {FinalPrice} EGP | After Tax: {FinalPriceAfterTax:0.00} | IMAX 3D: {(Is3D ? "Yes" : "No")}";
        }
    }
}
