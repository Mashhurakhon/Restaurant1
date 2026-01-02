using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Restaurant_1
{
    internal class EggOrder(int quantity)
    {
        private int _quantity = quantity;
        public static int requestCounter = 0;
        public int GetQuantity()
        {
            return _quantity;
        }
        public Nullable<int> GetQuality()
        {
            requestCounter++;
            if (requestCounter % 2 == 0)
                return null;

            Random rand = new Random();
            return rand.Next(101); ;
        }
        public void Crack() { 
            if(GetQuality() < 25)
                throw new Exception("Not enough eggs to fulfill order.");
        }
        public void DiscardShell() { }
        public void Cook() { }
    }
}
