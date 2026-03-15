using System;
using System.Numerics;
namespace Assignment06.Classes 
{
    public partial class Cinema
    {

       
        //PrintTikets
        public void PrintTikets()
        {
            Console.WriteLine("\nAll Tickets:");

            foreach (Ticket t in tickets)
            {
                if (t != null)
                    t.PrintTicket();
            }
        }


        //process ticket
        public static void ProcessTicket(Ticket t)
        {
            if (t != null)
                Console.WriteLine("\nProcess ticket:");
            t.PrintTicket();
        }



    }
}