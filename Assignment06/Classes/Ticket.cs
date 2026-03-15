using Assignment06.Interfaces;
using System;
namespace Assignment06.Classes
{
    public abstract class Ticket : IPrintable, IBookable, IClonable
    {
        private static int counter = 0;

        public bool IsBooked { get; private set; }

        public bool IsCansaled { get; private set; }

        public string MovieName { get; set; }

        private decimal price;
        public decimal Price
        {
            get { return price; }
            set
            {
                if (value > 0)
                    price = value;
                else
                    throw new ArgumentException("Price must be greater than 0");
            }
        }

        //Q1 b) two versions of setprice
        public void setPrice(decimal price)
        {
            Price = price;
        }

        public void setPrice(decimal price, decimal multiplier)
        {
            Price = price * multiplier;
        }

        public int TicketId { get; set; }  

        public Ticket(string movieName, decimal price)
        {
            MovieName = movieName;
            Price = price;
            TicketId = ++counter;
        }

        public decimal PriceAfterTax
        {
            get { return price * 1.14m; }  // 14% tax
        }

        public static int GetTotalTickets()
        {
            return counter;
        }




        //Bookable implementation
        public bool Booked()
        {
            if (IsBooked)
                return false;

            IsBooked = true;
            return true;
        }

        public bool Canceled()
        {
            if(IsCansaled)
               return false;
            IsCansaled = true;
            return true;

        }

        //printable implementation
        public virtual void PrintTicket()
        {
            Console.Write($"TicketId:{TicketId}| MovieName:{MovieName}| price:{Price}| PriceAfterTax: {PriceAfterTax} | Booked: {(IsBooked ? "Yes" : "No")}");
        }




        //clonable implementation

        public object Clone()
        {
            return MemberwiseClone();
        }

        //Abstract CalculateFinalPrice
        public abstract decimal CalculateFinalPrice();

    }

   
}