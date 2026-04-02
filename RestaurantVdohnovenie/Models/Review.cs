using System.ComponentModel.DataAnnotations;

namespace RestaurantVdohnovenie.Models
{
    public class Review
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string AuthorName { get; set; } = string.Empty;

        [Required]
        [StringLength(500)]
        public string Text { get; set; } = string.Empty;

        public int Rating { get; set; } = 5; // 1-5 звезд

        public bool IsApproved { get; set; } = false; // Только после подтверждения админом

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}