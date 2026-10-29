namespace PRMS
{
    public static class BillingCalculator
    {
        public static decimal CalculateSubtotal(decimal consultation, decimal test, decimal medicine, decimal room)
        {
            return consultation + test + medicine + room;
        }

        public static decimal CalculateTotal(decimal subtotal, decimal discount, decimal tax)
        {
            return subtotal - discount + tax;
        }
    }
}