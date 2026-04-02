using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RestaurantVdohnovenie.Models
{
    public class Booking
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Введите ваше имя")]
        [Display(Name = "Ваше имя")]
        [StringLength(100, ErrorMessage = "Имя не может быть длиннее 100 символов")]
        public string UserName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Введите номер телефона")]
        [Display(Name = "Телефон")]
        [Phone(ErrorMessage = "Введите корректный номер телефона")]
        [StringLength(20)]
        public string Phone { get; set; } = string.Empty;

        [Required(ErrorMessage = "Укажите количество гостей")]
        [Display(Name = "Количество гостей")]
        [Range(1, 50, ErrorMessage = "Количество гостей от 1 до 50")]
        public int GuestsCount { get; set; }

        [Required(ErrorMessage = "Выберите дату")]
        [Display(Name = "Дата")]
        [DataType(DataType.Date)]
        public DateTime Date { get; set; }

        [Required(ErrorMessage = "Выберите время")]
        [Display(Name = "Время")]
        [DataType(DataType.Time)]
        public string? Time { get; set; }

        [Display(Name = "Комментарий")]
        [StringLength(500, ErrorMessage = "Комментарий не может быть длиннее 500 символов")]
        public string? Comment { get; set; }

        [Display(Name = "Статус")]
        public string Status { get; set; } = "Pending";

        [Display(Name = "Дата создания")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}