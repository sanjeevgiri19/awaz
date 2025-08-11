using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;



namespace AwazNepal.Models
{
      public enum ReactionType
        {
            upvote,
            downvote
        }
    public class Response
    {
        [Key]
        public int Id { get; set; }

        [ForeignKey("User")]
        public int UserId { get; set; }

        public User User { get; set; }

        [ForeignKey("Post")]
        public int PostId { get; set; }

        public Post Post { get; set; }

        public bool IsAnonymous { get; set; }

        public string HashedId { get; set; }



        [Required]
        public ReactionType ReactionType { get; set; } // "upvote" or "downvote"

        public string Content { get; set; } // Optional comment

        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}