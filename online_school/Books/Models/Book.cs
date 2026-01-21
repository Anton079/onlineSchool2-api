using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace online_school.Books.Models
{
    [Table("books")]
    public class Book
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("id")]
        public int Id { get; set; }

        [Required]
        [Column("studenetId")]
        public int StudentId { get; set; }

        [Required]
        [Column("bookName")]
        public string BookName { get; set; }

        [Required]
        [Column("createdAt")]
        public DateTime CreatedAt { get; set; }
    }
}
