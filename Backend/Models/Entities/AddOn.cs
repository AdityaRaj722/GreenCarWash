namespace GreenCarWash.Models.Entities
{
    public class AddOn
    {
        public int Id { get; set; }
 
        public string Name{ get; set; }
 
        public string Price { get; set; }
 
        public bool IsActive { get; set; } = true;
    }
}