using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _2_Betalingsgateway
{
    // Interface defines a contract for payment processing
    public interface IPaymentProcessor
    {
        void Process(decimal amount);
    }
}
