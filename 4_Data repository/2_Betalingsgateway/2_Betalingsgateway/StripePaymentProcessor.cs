using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _2_Betalingsgateway
{
    // Concrete implementation for Stripe
    public class StripePaymentProcessor : IPaymentProcessor
    {
        public void Process(decimal amount)
        {
            Console.WriteLine($"Processing {amount:C} with Stripe.");
        }
    }
}
