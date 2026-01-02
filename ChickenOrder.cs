using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Restaurant_1
{
    internal class ChickenOrder(int quantity)
    {
        private int _quantity = quantity;
        public int GetQuantity() 
        {
            return _quantity;
        }
        public void CutUp() { }
        public void Cook() { }
     }
}
