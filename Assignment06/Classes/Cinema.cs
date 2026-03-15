using System;
using System.Numerics;
namespace Assignment06.Classes
{
    public partial class Cinema
    {
        public string CinemaName;
        private Projector projector;
        private Ticket[] tickets;

        public Cinema(string name)
        {
            CinemaName = name;
            projector = new Projector();    // Created inside Cinema
            tickets = new Ticket[20];       // Max 20 tickets
        }

        //AddTicket
        public void AddTicket(Ticket t)
        {
            for (int i = 0; i < tickets.Length; i++)
            {
                if (tickets[i] == null)
                {
                    tickets[i] = t;
                    Console.WriteLine("Ticket added successfully.");
                    return;
                }
            }

            Console.WriteLine("Cinema is full. Cannot add more tickets.");
        }



        //OpenCinema
        public void OpenCinema()
        {
            Console.WriteLine($"Cinema {CinemaName} is opening...");
            projector.Start();
        }

        //CloseCinema
        public void CloseCinema()
        {
            Console.WriteLine($"Cinema {CinemaName} is closing...");
            projector.Stop();
        }

       

    }
}