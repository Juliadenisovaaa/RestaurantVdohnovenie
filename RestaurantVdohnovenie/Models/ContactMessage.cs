using System.ComponentModel.DataAnnotations;

namespace RestaurantVdohnovenie.Models
{
    public class ContactMessage
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Введите ваше имя")]
        [Display(Name = "Ваше имя")]
        [StringLength(100, ErrorMessage = "Имя не может быть длиннее 100 символов")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Введите ваш email")]
        [Display(Name = "Email")]
        [EmailAddress(ErrorMessage = "Введите корректный email адрес")]
        [StringLength(100)]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Введите сообщение")]
        [Display(Name = "Сообщение")]
        [StringLength(2000, ErrorMessage = "Сообщение не может быть длиннее 2000 символов")]
        public string Message { get; set; } = string.Empty;

        [Display(Name = "Прочитано")]
        public bool IsRead { get; set; } = false;

        [Display(Name = "Дата отправки")]
        public DateTime SentAt { get; set; } = DateTime.Now;
    }
}