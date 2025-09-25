using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp13
{
    public interface IPayment
    {
        void ProcessPayment(Order order);
    }

    public class CreditCardPayment : IPayment
    {
        public void ProcessPayment(Order order)
        {
            //оплата картой
        }
    }    
    
    public class PayPalPayment : IPayment
    {
        public void ProcessPayment(Order order)
        {
            //оплата картой
        }
    }
}
