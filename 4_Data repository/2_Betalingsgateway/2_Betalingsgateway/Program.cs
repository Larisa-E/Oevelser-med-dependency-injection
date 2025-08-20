namespace _2_Betalingsgateway
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Swap between payment processors without changing CheckoutService
            IPaymentProcessor stripe = new StripePaymentProcessor();
            IPaymentProcessor paypal = new PayPalPaymentProcessor();
            IPaymentProcessor fake = new FakePaymentProcessor();

            // Use Stripe
            var checkoutStripe = new CheckoutService(stripe);
            checkoutStripe.Checkout(100);

            // Use PayPal
            var checkoutPayPal = new CheckoutService(paypal);
            checkoutPayPal.Checkout(200);

            // Use Fake for testing
            var checkoutFake = new CheckoutService(fake);
            checkoutFake.Checkout(999);
        }
    }
}
