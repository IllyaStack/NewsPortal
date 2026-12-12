using System.ComponentModel.DataAnnotations;

namespace NewsPortal.Models
{
    public class News
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        [Display(Name = "Ім'я")]
        public string? Name { get; set; }

        [MaxLength(500)]
        [Display(Name = "Опис")]
        public string? Description { get; set; }

        [Display(Name = "Зображення")]
        public string? Image {  get; set; }
    }
}
