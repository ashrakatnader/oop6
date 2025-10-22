using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace oop6
{
    internal class BuyOneGetOneDiscount : Discount
    {
        public BuyOneGetOneDiscount() : base("Buy One Get One")
        {
        }

        public override decimal CalculateDiscount(decimal price, int quantity)
        {
            return (price / 2) * (quantity / 2);
        }
    }
}
