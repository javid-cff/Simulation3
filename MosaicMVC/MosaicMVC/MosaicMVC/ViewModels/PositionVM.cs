using System.ComponentModel.DataAnnotations;

namespace MosaicMVC.ViewModels
{
    public class PositionVM
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Position can not be empty!Please write position correctly!")]
        [MaxLength(50)]
        public string Status { get; set; } = null!;
    }
}
