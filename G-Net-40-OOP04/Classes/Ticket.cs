using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace G_Net_40_OOP04.Classes
{

    //    1. Refactor the base Ticket class:
    //a.Add a PrintTicket() method that prints: TicketId, MovieName, Price, PriceAfterTax.
    //Child classes should be able to provide their own version of this method.
    //b.Add two versions of a SetPrice method — one that takes a decimal (sets price directly)
    //and one that takes a decimal base price and a decimal multiplier (sets price = base × multiplier).

    public class Ticket
    {
        #region Attributes
        private string movieName;
        private decimal price;
        private static int ticketCounter = 0;
        #endregion


        #region Properties


        public decimal PriceAfterTax => Price * 1.14m;

        public int TicketId { get; private set; }

        public string MovieName
        {
            get => movieName;
            set
            {

                if (!string.IsNullOrWhiteSpace(value))
                {
                    movieName = value;
                }
          
            }
        }
        public decimal Price
        {
            get => price;
            set
            {       
                if (value > 0)
                {
                    price = value;
                }   
            }
        }
        #endregion

 
        #region Contructor
        public Ticket(string movieName, decimal price)
        {
            MovieName = movieName;
            Price = price;
            ticketCounter++;
            TicketId = ticketCounter;
        }
        #endregion

        #region Methods

     
        public virtual string PrintTicket() => $"Ticket #{TicketId} | {MovieName} | Price: {Price} EGP | After Tax: {PriceAfterTax:0.00}EGP";

        // Method Overloading
        public decimal SetPrice(decimal price)
        {
            Price = price;
            return Price;
        }

        public decimal SetPrice(decimal basePrice, decimal multiplier)
        {
            Price = basePrice * multiplier;
            return Price;
        }

        //
        public static int GetTotalTickets() => ticketCounter;
        #endregion
    }
}
