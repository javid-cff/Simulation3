namespace MosaicMVC.Models
{
    public class Employee : BaseEntity
    {
        public string FullName { get; set; } = null!;
        public string? Description { get; set; }
        public string ImagePath { get; set; } = null!;
        public int PositionID { get; set; }
        public Position Position { get; set; } = null!;
    }
}
