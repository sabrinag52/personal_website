using System.ComponentModel.DataAnnotations;

namespace personal_website.Models
{
    public class CreateCommentDto
    {
        [Required]
        [MaxLength(2000)]
        public string Text { get; set; } = string.Empty;
    }

    public class UpdateCommentDto
    {
        [Required]
        [MaxLength(2000)]
        public string Text { get; set; } = string.Empty;
    }
}
