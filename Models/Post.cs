using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AwazNepal.Models
{
    public class Post
    {
        [Key]
        public int Id { get; set; }

        [ForeignKey("User")]
        public int UserId { get; set; }

        public User User { get; set; }

        [Required]
        public string Content { get; set; }

        public string[] MediaUrls { get; set; } // Store as JSON in DB

        [ForeignKey("Department")]
        public int DepartmentId { get; set; }

        public Department Department { get; set; }

        public bool IsAnonymous { get; set; }

        public string HashedId { get; set; } // For public visibility without exposing ID

        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}