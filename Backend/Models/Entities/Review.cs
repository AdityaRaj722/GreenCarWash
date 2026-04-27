namespace GreenCarWash.Models.Entities
{
    public class Review
    {
        public int Id { get; set; }
 
        public string CustomerId { get; set; }
 
        public string WasherId { get; set; }
 
        public int Rating { get; set; }
 
        public string Comment { get; set; }
    }
}