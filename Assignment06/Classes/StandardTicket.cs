using System;

namespace Assignment06.Classes
{
    public class StandardTicket : Ticket 
    {
        public string SeatNumber;
        public StandardTicket(string movieName, decimal price, string seatNumber) : base(movieName, price)
        {
            SeatNumber = seatNumber;
        }

       

        public override void PrintTicket()
        {
            base.PrintTicket();
            Console.WriteLine($"|Seat: {SeatNumber}");
        }


        public override decimal CalculateFinalPrice()
        {
            return PriceAfterTax;
        }

    }
}
