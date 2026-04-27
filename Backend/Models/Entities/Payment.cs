namespace GreenCarWash.Models.Entities
{
    public class Payment
    {
        public int Id { get; set; }
 
        public int OrderId { get; set; }
 
        public double Amount { get; set; }
 
        public string Status { get; set; } // Paid / Pending
 
        public DateTime PaymentDate { get; set; }
    }
}