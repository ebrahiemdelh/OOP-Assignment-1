using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_Assignment_1.Models
{
    public class Ticket
    {
        public string MovieName { get; set; } = default!;
        private double Price { get; set; } = 50;
        public string Seat { get; set; } = "A1";
        public Type TicketType { get; set; } = Type.Standard;
        public enum Type
        {
            Standard,
            VIP,
            IMAX
        }

        public void SetPrice(double price)
        {
            if (price > 0)
                Price = price;
            else throw new Exception("Invalid Price");
        }

        public double CalcTotal(double TaxPercent)
        {
            Price = Math.Round((1 + TaxPercent) * Price,2);
            return Price;
        }
        public void ApplyDiscount(double Discount)
        {
            if (Discount > 0 && Discount <= Price)
            {
                Price = (1 - Discount) * Price;
            string Message = $@"==== After Discount ====
Discount Before : {Discount}
Discount After : {0d}
Movie   : {MovieName}
Type    : {TicketType}
";
                Console.WriteLine(Message);
            }
            else throw new Exception("Invalid Discount");
        }
        public void PrintTicket()
        {
            string Message = $@"==== Ticket Info ====
Movie   : {MovieName}
Type    : {TicketType}
Seat    : {Seat}
Price   : {Price}
Total (14% Tax)   : {this.CalcTotal(0.14)}
";
            Console.WriteLine(Message);
        }
    }
}
