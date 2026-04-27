namespace GreenCarWash.DTOs.Review
{
    public class ReviewDTO
    {
        public int Id { get; set; }
        public string CustomerId { get; set; }
        public string WasherId { get; set; }
        public int Rating { get; set; }
        public string Comment { get; set; }
    }
}
