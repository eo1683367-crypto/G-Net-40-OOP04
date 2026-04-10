using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_Net_40_OOP04.Classes
{
    //  2. In each child class, provide its own version of PrintTicket():
    //  b. VIPTicket — prints the base ticket info, LoungeAccess, and ServiceFee.

    internal class VIPTicket : Ticket
    {

        #region Property
        public bool LoungeAccess { get; set; }
        public decimal ServiceFee { get; set; }
        #endregion
        #region Contructor
        public VIPTicket(string movieName, decimal price, bool loungeAccess) : base(movieName, price)
        {
            LoungeAccess = loungeAccess;
            ServiceFee = 50;
        }
        #endregion

        public override string PrintTicket()
        {
            return base.PrintTicket() + $"| Lounge : {(LoungeAccess ? "Yes" : "No")} | Service Fee: {ServiceFee} EGP"; ;
        }
    }
}
