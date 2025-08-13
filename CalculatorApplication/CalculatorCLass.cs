using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CalculatorApplication
{
    public class CalculatorClass
    {
        public delegate T Formula<T> (T arg1, T arg2);
        
        public event Formula<double> CalculateEvent
        {
       
            add
            {
                Console.WriteLine("Added the delegate to the CalculateEvent.");
                _calculateEvent += value;
            }
            remove
            {
                Console.WriteLine("Removed the delegate from the CalculateEvent.");
                _calculateEvent -= value;
            }
        }

        private Formula<double> _calculateEvent;

    
        public double GetSum(double num1, double num2)
        {
            return num1 + num2;
        }

        public double GetDifference(double num1, double num2)
        {
            return num1 - num2;
        }

       
        public double GetProduct(double num1, double num2)
        {
            return num1 * num2;
        }

    
        public double GetQuotient(double num1, double num2)
        {
           
            if (num2 == 0)
            {
                Console.WriteLine("Error: Division by zero is not allowed.");
                return double.NaN; 
            }
            return num1 / num2;
        }


        public double? ExecuteCalculation(double num1, double num2)
        {

            return _calculateEvent?.Invoke(num1, num2);
        }
    }
}