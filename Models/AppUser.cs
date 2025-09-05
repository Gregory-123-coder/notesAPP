using System.ComponentModel.DataAnnotations;

namespace NoteJwtMvc.Models
{
    public class AppUser
    {
        public int Id { get; set; }

        [Required, MaxLength(64)]
        public string UserName { get; set; } = string.Empty;

        [EmailAddress, MaxLength(256)]
        public string? Email { get; set; }

        [Required]
        public string PasswordHash { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public ICollection<Note> Notes { get; set; } = new List<Note>();
    }
}
