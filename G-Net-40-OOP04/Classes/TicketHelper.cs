using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_Net_40_OOP04.Classes
{
    // 4. Create a static method ProcessTicket(Ticket t) that takes any Ticket and calls PrintTicket() on it.

    public static class TicketHelper
    {
        public static void ProcessTicket(Ticket t)
        {
            Console.WriteLine(t.PrintTicket());
        }
    }
}
