using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _2_Betalingsgateway
{
    // Fake implementation for testing
    public class FakePaymentProcessor : IPaymentProcessor
    {
        public void Process(decimal amount)
        {
            Console.WriteLine($"[TEST] Pretending to process {amount:C}.");
        }
    }
}
