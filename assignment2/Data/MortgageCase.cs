using System.ComponentModel.DataAnnotations.Schema;
namespace assignment2.Data
{
    public class MortgageCase
    {
        public int Id { get; set; }
        public int CustomerId { get; set; }

        private decimal _amount;

        [Column(TypeName = "decimal(18,2)")]
        public decimal Amount
        {
            get => _amount;
            set
            {
                if (value <= 0)
                    throw new ArgumentException("Amount must be positive.");
                _amount = value;
            }
        }
        public string Status { get; set; } = "Pending";
        public Customer? Customer { get; set; }
    }
}
