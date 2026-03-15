using Assignment06.Interfaces;
using System;

namespace Assignment06.Classes
{
    public class BookingHelper 
    {
        // private static int bookingCounter = 0;

        //public static double CalcGroupDiscount(int numberOfTickets, double pricePerTicket)
        // {
        //     double total = numberOfTickets * pricePerTicket;

        //     if (numberOfTickets >= 5) {
        //         return total - total * 0.1;
        //             }
        //     return total;    
        // }

        // public static string GenerateBookingReference()
        // {
        //     bookingCounter++;
        //     return $"BK-{bookingCounter}";

        // }

        public static void PrintAll(IPrintable [] printable)
        {
            foreach (IPrintable item in printable)
            {
                item.PrintTicket();
            }

        }


    }
}
