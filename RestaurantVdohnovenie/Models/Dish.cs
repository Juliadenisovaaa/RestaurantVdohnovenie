using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RestaurantVdohnovenie.Models
{
    public class Dish
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Название блюда обязательно")]
        [Display(Name = "Название блюда")]
        [StringLength(100, ErrorMessage = "Название не может быть длиннее 100 символов")]
        public string Name { get; set; } = string.Empty;

        [Display(Name = "Описание")]
        [StringLength(500, ErrorMessage = "Описание не может быть длиннее 500 символов")]
        public string? Description { get; set; }

        [Required(ErrorMessage = "Цена обязательна")]
        [Display(Name = "Цена")]
        [Column(TypeName = "decimal(18,2)")]

        public decimal Price { get; set; }

        [Required(ErrorMessage = "Категория обязательна")]
        [Display(Name = "Категория")]
        [StringLength(50, ErrorMessage = "Категория не может быть длиннее 50 символов")]
        public string Category { get; set; } = string.Empty;

        [Display(Name = "Изображение")]
        public string? ImagePath { get; set; }
    }
}