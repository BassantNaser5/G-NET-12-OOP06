using System;
namespace Assignment06.Classes
{
    public class VIPTicket : Ticket
    {
        bool LoungeAccess;
        decimal ServiceFee = 50m;

        

        public VIPTicket(string movieName, decimal price, bool loungeAccess) : base(movieName, price + 50m)
        {
            LoungeAccess = loungeAccess;
        }


        public override void PrintTicket()
        {
            base.PrintTicket();
            Console.WriteLine($"| Lounge Access: {LoungeAccess}|Service Fee: {ServiceFee}");
        }

        public override decimal CalculateFinalPrice()
        {
            return PriceAfterTax + 50m;
        }
    }
}
