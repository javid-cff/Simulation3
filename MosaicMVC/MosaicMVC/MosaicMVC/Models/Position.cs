namespace MosaicMVC.Models
{
    public class Position : BaseEntity
    {
        public string Status { get; set; } = null!;

        public ICollection<Employee> Employees { get; set; } = new List<Employee>();
    }
}
