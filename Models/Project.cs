using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AwazNepal.Models
{
    public class Project
    {
        [Key]
        public int Id { get; set; }

        [ForeignKey("User")]
        public int UserId { get; set; }


        public User User { get; set; }

        [ForeignKey("Post")]
        public int PostId { get; set; }

        public Post Post { get; set; }

        public DateTime? Deadline { get; set; }

        public decimal Budget { get; set; }

        [Required, StringLength(100)]
        public string Title { get; set; }

        [StringLength(500)]
        public string Description { get; set; }

        [Required]
        public string Status { get; set; } // "not started", "in progress", "completed"

        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}