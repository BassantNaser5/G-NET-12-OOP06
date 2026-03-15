using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment06.Classes
{
    public static class ExtensionGenerate
    {

        public static string GenerateReceipt(this Ticket ticket)
        {
            return
                $@"========== RECEIPT ==========
                  Movie    : {ticket.MovieName}
                  Type     : {ticket.GetType().Name}
                  Price    : {ticket.Price}
                  Final    : {ticket.PriceAfterTax}
                  Status   : {(ticket.IsBooked ? "Booked" : "Not Booked")}
                =============================";
        }


        public static decimal TotalRevenue(this Ticket[] tickets)
        {
            decimal total = 0;

            foreach (var ticket in tickets)
            {
                if (ticket.IsBooked)
                    total += ticket.PriceAfterTax;
            }

            return total;
        }
    }
}
