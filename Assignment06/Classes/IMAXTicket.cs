using System;
using System.Threading.Channels;
namespace Assignment06.Classes
{
    public class IMAXTicket : Ticket
    {
        bool Is3D;
        public IMAXTicket(string movieName, decimal price, bool is3D) : base(movieName, is3D ? price + 30m : price)
        {
            Is3D = is3D;
        }

        

        public  override void PrintTicket()
        {
            base.PrintTicket();
            Console.WriteLine($"|Is 3D:{Is3D}");
        }


        public override decimal CalculateFinalPrice()
        {
            return PriceAfterTax;
        }
    }
}
