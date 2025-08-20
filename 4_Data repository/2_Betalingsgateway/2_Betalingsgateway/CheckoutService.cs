using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _2_Betalingsgateway
{
    // Service depends on abstraction, not concrete implementation
    public class CheckoutService
    {
        private readonly IPaymentProcessor _paymentProcessor;

        // Dependency is injected via constructor
        public CheckoutService(IPaymentProcessor paymentProcessor)
        {
            _paymentProcessor = paymentProcessor;
        }

        public void Checkout(decimal amount)
        {
            _paymentProcessor.Process(amount);
        }
    }
}
