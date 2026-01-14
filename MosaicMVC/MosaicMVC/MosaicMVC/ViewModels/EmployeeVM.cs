using System.ComponentModel.DataAnnotations;

namespace MosaicMVC.ViewModels
{
    public class EmployeeVM
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Fullname can not be empty!Please write fullname correctly!")]
        [MaxLength(50)]
        [MinLength(3)]
        public string FullName { get; set; } = null!;
        [MaxLength(500)]
        [MinLength(15)]
        public string? Description { get; set; }
        public string ImagePath { get; set; } = null!;
        public int PositionID { get; set; }
        public string PositionName { get; set; }
        [Required(ErrorMessage = "Image can not be empty! Please choose an image!")]
        public IFormFile Image { get; set; } = null!;
    }
}
