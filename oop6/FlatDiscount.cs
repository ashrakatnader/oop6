using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace oop6
{
    internal class FlatDiscount : Discount
    {
        public decimal Amount { get; set; }

        public FlatDiscount(decimal amount) : base("Flat Discount")
        {
            Amount = amount;
        }

        public override decimal CalculateDiscount(decimal price, int quantity)
        {
            return Amount * Math.Min(quantity, 1);
        }
    }
}
