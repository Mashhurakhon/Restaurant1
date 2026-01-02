using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Restaurant_1
{
    internal class Employee
    {
        public int requestCounter = 0;
        public object newRequestInstance;
        public object copiedRequestInstance = null;
        public bool cooked = false;
        public Employee() { }

        public object NewRequest(string menuItem, int quantity) 
        {
            cooked = false;
            requestCounter++;
            object instance;
            bool isForgotten = requestCounter % 3 == 0;
            if (menuItem == "egg") {
                instance = isForgotten 
                    ? new ChickenOrder(quantity) 
                    : new EggOrder(quantity);
            }
            else if(menuItem == "chicken"){
                instance = isForgotten
                    ? new EggOrder(quantity)
                    : new ChickenOrder(quantity);
            }
            else
            {
                throw new Exception("wrong request");
            }
            newRequestInstance = instance;
            return instance;
        }

        public object CopyRequest()
        {
            if(copiedRequestInstance == null)
            {
                copiedRequestInstance = newRequestInstance;
                throw new Exception("No request to copy.");
            }
            copiedRequestInstance = newRequestInstance;
            return copiedRequestInstance;
            
        }

        public string Inspect(object requestObject) 
        {
            if (requestObject is ChickenOrder)
                return "No inspection is required";
            if (requestObject is EggOrder eggOrder)
                return $"Egg quality: {eggOrder.GetQuality()}";
            throw new ArgumentException("Unknown request type");
        }

        public string PrepareFood(object requestObject) 
        {
            if(cooked)
                throw new Exception("Employee is already cooking this order.");
            cooked = true;
            if (requestObject is ChickenOrder chickenOrder)
            {
                int quantity = chickenOrder.GetQuantity();
                for(int i=0; i<quantity; i++)
                {
                    chickenOrder.CutUp();
                }
                chickenOrder.Cook();
                return "Chicken preparation is completed!";
            }
            else
            {
                int rottenEggs = 0;
                EggOrder eggOrder = requestObject as EggOrder;
                int quantity = eggOrder.GetQuantity();
                for (int i = 0; i < quantity; i++)
                {
                    try
                    {
                        eggOrder.Crack();
                    }
                    catch(Exception ex)
                    {
                        rottenEggs++;
                    }
                    finally
                    {
                        eggOrder.DiscardShell();
                    }
                    
                }
                eggOrder.Cook();
                return $"Eggs preparation is completed! The number of rotten eggs: {rottenEggs}.";
            }
        }
    }
}
