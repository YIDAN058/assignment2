namespace assignment2.Services
{
    public static class MortgageValidator
    {
        public static bool IsValidAmount(decimal amount) => amount > 0;

        public static bool IsValidTransition(string from, string to)
        {
            return (from, to) switch
            {
                ("Pending", "Approved") => true,
                ("Pending", "Rejected") => true,
                ("Approved", "Closed") => true,
                ("Rejected", "Closed") => true,
                _ => false
            };
        }
    }
}