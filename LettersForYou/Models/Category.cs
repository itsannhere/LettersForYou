using System.ComponentModel.DataAnnotations;

namespace LettersForYou.Models
{
    public class Category
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Category name is required!")]
        [MaxLength(50, ErrorMessage = "Category name cannot exceed 50 characters!")]
        public string Name { get; set; }
        public string? Description { get; set; }

        public ICollection<Post> Posts { get; set; }
    }
}
